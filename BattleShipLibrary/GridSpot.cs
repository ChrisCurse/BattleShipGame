using System;

namespace BattleShipLibrary
{
    public class GridSpot
    {
        public GridSpot(string location)
        {
            this.Location = location;
            Status = Status.Empty; // Initialize the spot as empty
        }
        public string Location
        {
            get { return _location; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Location cannot be null or empty.");
                }
                else if (value.Length != 2 || !char.IsLetter(value[0]) || !int.TryParse(value.Substring(1), out _))
                {
                    // Check if the first character is a letter and the second character is a digit
                    // This ensures that the location is in the format 'A1', 'B2', etc.
                    
                        throw new ArgumentException("Location must be in the format 'A1', 'B2', etc.");
                }
                //else if (value[0] < 'A' || value[0] > 'J' || value[1] < '1' || value[1] > '9')
                //{
                //    throw new ArgumentOutOfRangeException("Location must be within the range A1 to J9.");
                //}
                _location = value.ToUpper();
            }
        }
        string _location;
        public char SpotLetter 
        { 
            get { return _location[0]; } 
        }

        public int SpotNumber 
        { 
            get { return int.Parse(_location.Substring(1)); }
        }

        public Status Status { get; set; }

        //public bool IsValidSpot()
        //{
        //    switch (this.Status)
        //    {
        //        default:
        //            break;
        //    }

        //}

    }
    public enum Status
    {
        Empty, //No ship placed here
        Ship, //Ship placed here
        Hit, //Ship hit here
        Miss //Shot fired here but no ship

    }

   
}