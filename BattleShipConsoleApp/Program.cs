using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BattleShipLibrary;

namespace BattleShipConsoleApp
{
    public static class Program
    {
        static string gridSize = Properties.Settings.Default.BoardGridSize;
        static string playerCount = Properties.Settings.Default.PlayerCount;
        static void Main(string[] args)
        {
            

            MainGame game = new MainGame(gridSize: gridSize, countOfPlayers: playerCount);
            game.Start();
            game.PlayGame();

            Console.ReadLine();
        }
    }
}
