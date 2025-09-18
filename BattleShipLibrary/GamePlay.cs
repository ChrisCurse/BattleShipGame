using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BattleShipLibrary.Models;

namespace BattleShipLibrary
{
    public class GamePlay
    {
        public GamePlay(List<UserModel> players)
        {
            if (players == null || players.Count < 2)
            {
                throw new ArgumentException("At least two players are required to start a game.");
            }
            Players = players;
        }

        public List<UserModel> Players { get; set; }

        public List<UserModel> RemainingPlayers
        {
            get
            {
                return Players.Where(p => p.RemainingFleet.Count > 0).ToList();
            }
        }
        public int RemainingPlayersCount
        {
            get
            {
                return Players.Where(p => p.RemainingFleet.Count > 0).ToList().Count;
            }
        }
        public int TotalPlayersCount
        {
            get
            {
                return Players.Count;
            }
        }


        public string DisplayGameStatus(int roundNumber)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Current ROUND: {roundNumber}\n");
            foreach (var player in Players)
            {
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfShipsRemaining()} ships remaining.");
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfHits()} hits and {player.GetNumberOfMisses()} misses.");
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfCasualties()} casualties.");
                sb.AppendLine("------------------------------------------------------------------------------------------------\n");
            }
            return sb.ToString();
        }

        public bool IsGameOver()
        {
            return Players.Count(p=> p.RemainingFleet.Count > 0) <= 1;
        }

     
    }
}
