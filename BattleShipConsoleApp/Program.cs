using BattleShipLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShipConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            MainGame game = new MainGame();
            game.InitializeGame();

        }
    }

    public class MainGame
    {
        public MainGame(int? countOfPlayers = null)
        {
            try
            {

                if (countOfPlayers.HasValue)
                {
                    GamePlayerCount = countOfPlayers.Value;
                }
                else
                {
                    // Default player count from settings
                    GamePlayerCount = GetPlayerCountFromSettings();
                }
                GetGridSizeFromSettings();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
        public int GamePlayerCount { get; private set; }
        public int GameGridSize { get; private set; } = 25; // Default grid size, can be changed later
        public GamePlay GamePlay { get; private set; }
        public void InitializeGame()
        {
            // Initialize game settings, load resources, etc.
            StartGame();
            //Console.WriteLine($"Game initialized with {GamePlayerCount} players.");
        }
        public void StartGame()
        {
            // Initialize game components, players, and start the game loop
            Console.WriteLine("Welcome to Battleship!");
            // Here you would typically create instances of UserModel, UserManager, and GamePlay
            // and handle user input for ship placement and shooting.
            List<UserModel> players = new List<UserModel>();

            for (int i = 0; i < GamePlayerCount; i++)
            {
                players.Add(InitializeAPlayer());
                // Logic for each player's turn would go here
            }
            GamePlay = new GamePlay(players);
        }
        public UserModel InitializeAPlayer()
        {
            Console.WriteLine(UserManager.AskForName());
            string usersName = Console.ReadLine();
            UserModel player = new UserModel(usersName, GameGridSize);
            Console.WriteLine("\n");

            int placements = (int)Math.Sqrt(GameGridSize);
            Console.WriteLine(UserManager.TellPlacementSize(placements));

            int i = 0;
            List<string> shipLocations = new List<string>();
            Console.WriteLine("\n\n\n");
            Console.WriteLine(player.UserGrid.DisplayGrid());
            Console.WriteLine("\n\n\n"); 
            do
            {
                Console.WriteLine(UserManager.TellHowManyShipPlacesLeft(placements - i));
                Console.WriteLine(UserManager.AskForShipPlacement());
                string shipLocation = Console.ReadLine();
                try
                {
                    if (shipLocations.Contains(shipLocation))
                    {
                        Console.WriteLine("You have already placed a ship at this location. Please choose a different location.");
                        continue;
                    }
                    else if (!player.UserGrid.IsValidSpot(new GridSpot(shipLocation)))
                    {

                        Console.WriteLine("The placed that you have selected is not a valid spot or place for a ship. Please choose a different location. ");
                        // Check if the location is valid (e.g., A1, B2, etc.)
                        //
                        if (shipLocation.ToString().Length >= 2 && placements.ToString().Length <2) 
                        { 
                            Console.WriteLine("Please choose a valid grid/spot. A single letter and single digit is acceptable in the (e.g., A1, B2) format. "); 
                        
                        }
                        continue;

                    }
                    else
                    {
                        shipLocations.Add(shipLocation);
                        i++;
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message + "\n UUUUUUHHHH OOOOOOHHHH");
                    Console.WriteLine("Please try again.");
                    continue;
                }
            } while (i < placements);

            foreach (var location in shipLocations)
            {
                GridSpot spot = new GridSpot(location);
                player.ShipLocations.Add(spot);
            }
            Console.Clear();
            return player;
            
        }
        private int GetPlayerCountFromSettings()
        {
            // This method can be used to retrieve the player count from settings if needed
            if (int.TryParse(Properties.Settings.Default.PlayerCount, out int result))
            {
                return result;
            }
            else
            {
                throw new InvalidOperationException("Invalid player count in settings.");

            }
        }
        private int GetGridSizeFromSettings()
        {
            // This method can be used to retrieve the grid size from settings if needed
            if (int.TryParse(Properties.Settings.Default.BoardGridSize, out int result))
            {
                return result;
            }
            else
            {
                throw new InvalidOperationException("Invalid grid size in settings.");
            }
        }
    }
}
