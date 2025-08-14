using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        

        public string DisplayGameStatus()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var player in Players)
            {
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfShipsRemaining()} ships remaining.");
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfHits()} hits and {player.GetNumberOfMisses()} misses.");
                sb.AppendLine($"{player.UserName} has {player.GetNumberOfCasualties()} casualties.");
                sb.AppendLine("------------------------------------------------------------------------------------------------\n");
            }
            return sb.ToString();
        }
    }
}
