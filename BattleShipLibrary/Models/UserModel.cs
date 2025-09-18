using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipLibrary.Models
{
    public class UserModel
    {
        public UserModel(string name, int numberOfSpaces)
        {
            UserName = name;
            UserGrid = new GridModel(numberOfSpaces);
            Initialize();
        }
        private void Initialize()
        {
            if (string.IsNullOrEmpty(UserName))
            {
                throw new ArgumentException("User name cannot be null or empty.");
            }
            if (UserGrid == null)
            {
                throw new ArgumentNullException(nameof(UserGrid), "User grid cannot be null.");
            }
            _shipLocations = new List<GridSpotModel>();
            ShotList = new List<ShotsTaken>();
        }
        public string UserName { get; set; }
        // Updated property to avoid using the 'field' keyword, which is causing the CS8652 error.
        public List<GridSpotModel> ShipLocations
        {
            get { return _shipLocations; }
            private set { _shipLocations = value; }
        }
        private List<GridSpotModel> _shipLocations;

        //List of all shots taken by the user on the opponent's grid
        public List<ShotsTaken> ShotList { get; set; }
        public List<GridSpotModel> RemainingFleet { get { return ShipLocations.Where(x => x.Status == SpotStatus.Ship).ToList(); } }
        public List<GridSpotModel> Casualties { get { return ShipLocations.Where(x => x.Status == SpotStatus.Hit).ToList(); } }
        public List<ShotsTaken> MissedShots { get { return ShotList.Where(x => x.Item2.Status == SpotStatus.Miss).ToList(); } }
        public List<ShotsTaken> HitShots { get { return ShotList.Where(x => x.Item2.Status == SpotStatus.Hit).ToList(); } }

        public GridModel UserGrid { get; private set; }

        public class ShotsTaken : Tuple<string, GridSpotModel>
        {
            public ShotsTaken(string OpponentsName, GridSpotModel gridSpot) : base(OpponentsName, gridSpot)
            {
                if (string.IsNullOrEmpty(OpponentsName))
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }
                if (gridSpot == null)
                {
                    throw new ArgumentNullException(nameof(gridSpot), "GridSpot cannot be null.");
                }
            }
        }

        public int GetNumberOfShipsRemaining()
        {
            return ShipLocations.Count(x => x.Status == SpotStatus.Ship);
        }

        public int GetNumberOfHits()
        {
            return HitShots.Count;
        }

        public int GetNumberOfMisses()
        {
            return MissedShots.Count;
        }

        public int GetNumberOfCasualties()
        {
            return Casualties.Count;
        }

        public int GetNumberOfShotsTaken()
        {
            return ShotList.Count;
        }
        public bool ReceiveShot(GridSpotModel spot)
        { bool result = false;
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot), "GridSpot cannot be null.");
            }
            if (!UserGrid.IsValidSpot(spot))
            {
                throw new Exception($"Spot {spot.Location} not available on the board"); // Spot is not available for a shot
            }
            // Mark the spot as hit or miss based on the status of the spot
            if (ShipLocations.Any(s => s.Location == spot.Location && s.Status == SpotStatus.Ship))
            {
                var spotFound = ShipLocations.First(s => s.Location == spot.Location);
                spotFound.Status = SpotStatus.Hit;// Mark the ship as hit
                result = true; // Hit
            }
            else
            {
                spot.Status = SpotStatus.Miss;
                result = false; // Miss
            }
            updateUserGrid();
            return result;
        }

        public bool AttackOpponent(UserModel opponent, GridSpotModel spot)
        {
            if (opponent == null)
            {
                throw new ArgumentNullException(nameof(opponent), "Opponent cannot be null.");
            }
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot), "GridSpot cannot be null.");
            }
            if (!opponent.UserGrid.IsValidSpot(spot))
            {
                throw new Exception($"Spot {spot.Location} not available on the opponent's board"); // Spot is not available for a shot
            }
            bool hit = opponent.ReceiveShot(spot);
            ShotList.Add(new ShotsTaken(opponent.UserName, spot)); // Record the shot taken
            return hit; // Return whether the shot was a hit or miss
        }

        public void PlaceShip(GridSpotModel spot)
        {
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot), "GridSpot cannot be null.");
            }
            if (!UserGrid.IsSpotAvailable(spot))
            {
                throw new Exception($"Spot {spot.Location} not available for ship placement"); // Spot is not available for ship placement
            }
            spot.Status = SpotStatus.Ship; // Mark the spot as occupied by a ship
            ShipLocations.Add(spot); // Add the ship to the user's ship locations
            updateUserGrid();
        }

        private void updateUserGrid() 
        {
            foreach (var ship in ShipLocations)
            {
                UserGrid.updateGridSpotStatus(ship.Location, ship.Status);
            }
            

        }

       
    }

}
