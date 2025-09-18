using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BattleShipLibrary.Models
{
    public class GridModel
    {
        private int _numRows;
        private int _numSpaces;
        public GridModel(int numSpaces)
        {
            if (numSpaces < 1 || numSpaces > 100)
            {
                throw new ArgumentOutOfRangeException("Number of spaces must be between 1 and 100.");
            }
            if (!IsPerfectSquare(numSpaces, out int root))
            {
                throw new ArgumentException("Number must be a perfect square: \n Try anyone of these: 1, 4, 9, 16, 25, 36, 49, 64, 81, and 100");
            }

            _spaces = new List<GridSpotModel>(numSpaces);

            for (int i = 0; i < root; i++)
            {
                string letter = ((char)('A' + i)).ToString();
                int StartingNumber = 1;
                while (StartingNumber <= root)
                {
                    Spaces.Add(new GridSpotModel(letter + StartingNumber));
                    StartingNumber++;
                }


            }
            _numSpaces = numSpaces;
            _numRows = root;

        }

        private bool IsPerfectSquare(int numSpaces, out int root)
        {
            root = (int)Math.Sqrt(numSpaces);
            return root * root == numSpaces;


        }
        private string ReplaceWithHitOrMissSymbol(string gridDisplay)
        {
            List<GridSpotModel> hitSpots = Spaces.Where(s => s.Status == SpotStatus.Hit).ToList();
            List<GridSpotModel> missSpots = Spaces.Where(s => s.Status == SpotStatus.Miss).ToList();

            foreach (var spot in hitSpots)
            {
                gridDisplay = gridDisplay.Replace(spot.Location, "X"); // Replace hit spots with 'X'
            }
            foreach (var spot in missSpots)
            {
                gridDisplay = gridDisplay.Replace(spot.Location, "O"); // Replace miss spots with 'O'
            }
            return gridDisplay;
        }
        public List<GridSpotModel> Spaces { get { return _spaces; }   }
        private List<GridSpotModel> _spaces;

        public void updateGridSpotStatus(string location, SpotStatus status)
        {
            GridSpotModel space = Spaces.Where(s => s.Location.Equals(location, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            if (space != null)
            {
                space.Status = status;
            }
            else
            {
                throw new ArgumentException($"Location {location} not found in the grid.");
            }
        }
        public string DisplayGrid(bool flipped = false)
        {
            string gridDisplay = string.Empty;
            if (!flipped)
            {

                for (int i = 0; i < Spaces.Count; i++)
                {
                    gridDisplay += Spaces[i].Location + " ";
                    if ((i + 1) % _numRows == 0)
                    {
                        gridDisplay += Environment.NewLine; // New line after each row
                    }
                }
            }
            else
            {
                int StartingIndex = 0;
                do
                {
                    gridDisplay += Spaces[StartingIndex].Location + " ";
                    for (int i = StartingIndex + _numRows; i < Spaces.Count; i += _numRows)
                    {
                        gridDisplay += Spaces[i].Location + " ";
                    }

                    gridDisplay += Environment.NewLine; // New line after each row
                    StartingIndex += 1;
                } while (StartingIndex < _numRows);


            }

            ReplaceWithHitOrMissSymbol(gridDisplay); // Call to replace hits and misses with symbols

            return gridDisplay;

        }
        public bool IsLocationAttackable(string location) 
        { GridSpotModel space = Spaces.Where(s => s.Location.Equals( location, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            switch (space.Status) 
            {

                case SpotStatus.Empty:
                    return true; // Spot is empty, available for placement
                case SpotStatus.Ship:
                    return true; // Spot has a ship, not available
                default:
                    return false; // Spot is either Hit or Miss, not available
                    break;

            }
        
        
        }


        //Function to check if a spot is available for placement
        public bool IsSpotAvailable(GridSpotModel spot)
        {
            switch (spot.Status)
            {
                case SpotStatus.Empty:
                    return true; // Spot is empty, available for placement
                case SpotStatus.Ship:
                    return false; // Spot has a ship, not available
                default:
                    return false; // Spot is either Hit or Miss, not available
                    break;
            }

        }
        // Function to check if a spot is valid for a shot
        public bool IsValidSpot(GridSpotModel spot)
        {
            // Check if the spot is within the grid boundaries
            return Spaces.Any(s => s.Location.Equals( spot.Location, StringComparison.OrdinalIgnoreCase));
        }
        public bool IsValidSpot(string location)
        {
            // Check if the spot is within the grid boundaries
            return Spaces.Any(s => s.Location.Equals( location,StringComparison.OrdinalIgnoreCase));
        }

        public GridSpotModel GetGridSpot(string Location)
        {
            return Spaces.Where(s => s.Location.Equals(Location,StringComparison.OrdinalIgnoreCase)).FirstOrDefault();




        }
    }
}
