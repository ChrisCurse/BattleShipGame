
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipLibrary
{
    public class UserManager
    {

        public string AskForName() 
        { 
        
            return "Please enter your name: ";


        }

        public string AskForShipPlacement()
        {
            return "Please enter the location of your ship (e.g., A1, B2): ";
        }

        public string AskForShotLocation()
        {
            return "Please enter the location you want to shoot at (e.g., A1, B2): ";
        }
    }
}
