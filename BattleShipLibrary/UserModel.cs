using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipLibrary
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
            _shipLocations = new List<GridSpot>();
            ShotList = new List<ShotsTaken>();
        }
        public string UserName { get; set; }
        // Updated property to avoid using the 'field' keyword, which is causing the CS8652 error.
        public List<GridSpot> ShipLocations
        {
            get { return _shipLocations; }
            private set { _shipLocations = value; }
        }
        private List<GridSpot> _shipLocations;

        //List of all shots taken by the user on the opponent's grid
        public List<ShotsTaken> ShotList { get; set; }
        public List<GridSpot> RemainingFleet { get { return ShipLocations.Where(x => x.Status == Status.Ship).ToList(); } }
        public List<GridSpot> Casualties { get { return ShipLocations.Where(x => x.Status == Status.Hit).ToList(); } }
        public List<ShotsTaken> MissedShots { get { return ShotList.Where(x => x.Item2.Status == Status.Miss).ToList(); } }
        public List<ShotsTaken> HitShots { get { return ShotList.Where(x => x.Item2.Status == Status.Hit).ToList(); } }

        public GridModel UserGrid { get; private set; }

        public class ShotsTaken : Tuple<string, GridSpot>
        {
            public ShotsTaken(string OpponentsName, GridSpot gridSpot) : base(OpponentsName, gridSpot)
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
            return ShipLocations.Count(x => x.Status == Status.Ship);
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
        public bool ReceiveShot(GridSpot spot)
        {
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot), "GridSpot cannot be null.");
            }
            if (!UserGrid.IsValidSpot(spot))
            {
                throw new Exception($"Spot {spot.Location} not available on the board"); // Spot is not available for a shot
            }
            // Mark the spot as hit or miss based on the status of the spot
            if (ShipLocations.Any(s => s.Location == spot.Location && s.Status == Status.Ship))
            {
                ShipLocations.First(s => s.Location == spot.Location).Status = Status.Hit; // Mark the ship as hit
                return true; // Hit
            }
            else
            {
                spot.Status = Status.Miss;
                return false; // Miss
            }
        }

        public bool AttackOpponent(UserModel opponent, GridSpot spot)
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

        public void PlaceShip(GridSpot spot)
        {
            if (spot == null)
            {
                throw new ArgumentNullException(nameof(spot), "GridSpot cannot be null.");
            }
            if (!UserGrid.IsSpotAvailable(spot))
            {
                throw new Exception($"Spot {spot.Location} not available for ship placement"); // Spot is not available for ship placement
            }
            spot.Status = Status.Ship; // Mark the spot as occupied by a ship
            ShipLocations.Add(spot); // Add the ship to the user's ship locations
        }

       
    }

}
