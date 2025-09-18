
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BattleShipLibrary.Models;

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

        public static string AskForShotLocation(UserModel attacker, UserModel opponent)
        {
            return $"Hey {attacker.UserName.ToUpper()} \n\n" +
                $"You are ATTACKING {opponent.UserName.ToUpper()}\n"
                + "Please enter the location you want to shoot at (e.g., A1, B2): \n\n\n" +
                
                opponent.UserGrid.DisplayGrid();
        }
        public static string AskForPlayerToAttack(IEnumerable<string> choices)
        {
            StringBuilder str = new StringBuilder(); 
            str.AppendLine( "Please enter the name of the player you want to attack: \n");
            foreach (var choice in choices)
            {
                str.AppendLine($" - {choice}");
            }
            str.AppendLine("Type the name exactly as shown above.");
            str.AppendLine("Case should not matter.");
            return str.ToString();
        }

        public static string TellHowManyShipPlacesLeft(int numberOfShips)
        {
            return $"You have {numberOfShips} ship placements left.";
        }
        public static string TellInvalidPlacement()
        {
            return "Invalid placement. Please try again.";
        }
        public static string GreetUserForTurn(string userName)
        {
            return $"Hello, {userName}! Your turn!\n";
        }

        public static IEnumerable<string> Intro()
        {
            yield return "Welcome to Battleship!";
            yield return "In this game, you will place your ships on a grid and try to sink your opponent's ships.";
            yield return "Each player will take turns shooting at each other's grids.";
            yield return "The first player to sink all of the opponent's ships wins!";
            yield return "Let's get started!";
            yield return "Game is now in progress...";
            yield return "Game is now in progress..";
            yield return "Game is now in progress.";
            yield return "Loading.";
            yield return "Loading..";
            yield return "Loading...";
        }

        public static string DisplayHitOrMiss(string location, bool hit)
        {
            string didYouHit = string.Empty;
            if (hit)
            {
                didYouHit = $"  YOU HIT !!! ";
            }
            else
            {
                didYouHit = $"YOU MISSED !!!";
            }

            StringBuilder sb = new StringBuilder();

            sb.AppendLine($" --------------- ");
            sb.AppendLine($"|               |");
            sb.AppendLine($"| 1234567891234|");
            sb.AppendLine($"|               |");
            sb.AppendLine($"|               |");
            sb.AppendLine($"|      "+$"{location}"+"       |");
            sb.AppendLine($"|               |");
            sb.AppendLine($"|               |");
            sb.AppendLine($" --------------- ");

            sb.Replace("1234567891234", didYouHit);
            return sb.ToString();

        }

        public static string OpponentFound(string opponentName)
        {
            return $"You have found {opponentName}!";
        }
        public static string YouCanAttackOpponent(string opponentName)
        {
            return $"You can  now attack {opponentName}";
        }
        public static string FeedbackOnChoiceOfAttack(bool isAnAnswer,bool isAttackable, bool isValid)
        {
            string MessageToUser = string.Empty;
            if (!isAnAnswer)
            {
                MessageToUser += "You did not enter anything. Please try again.\n ";
            }
            else if (!isAttackable)
            {
                MessageToUser += "\nSORRY!!! \n You cannot attack this player at this location.\n You or someone else may have already fired here. \n Please try again.\n";
            }
            else if (!isValid)
            {
                MessageToUser += "Invalid location. Please try again.\n";
            }
            else
            {
                MessageToUser += "Your attack was successful!\n";
            }
            return MessageToUser;
        }
    }
}
