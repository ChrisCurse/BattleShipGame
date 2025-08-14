
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipLibrary
{
    public static class UserManager
    {

        public static string AskForName() 
        { 
        
            return "Please enter your name: ";


        }

        public static string TellPlacementSize(int numberOfPlacement)
        {
            return $"You get {numberOfPlacement} locations to place your ships. Only 1 ship per location ";
        }
        public static string AskForShipPlacement()
        {
            return "Please enter the location of your ship (e.g., A1, B2): ";
        }

        public static string AskForShotLocation()
        {
            return "Please enter the location you want to shoot at (e.g., A1, B2): ";
        }

        public static string TellHowManyShipPlacesLeft(int numberOfShips)
        {
            return $"You have {numberOfShips} ship placements left.";
        }
        
        //public static string TellHowManyPlacementsInTotal(int totalPlacements)
        //{
        //    return $"You have a total of {totalPlacements} placements.";
        //}
    }
}
