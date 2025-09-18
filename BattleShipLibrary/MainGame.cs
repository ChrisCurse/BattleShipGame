using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BattleShipLibrary.Models;

namespace BattleShipLibrary
{
    public class MainGame
    {
        public int GamePlayerCount { get; private set; }
        public int GameGridSize { get; private set; } = 25; // Default grid size, can be changed later
        public GamePlay GamePlay { get; private set; }
        public MainGame(string gridSize, string countOfPlayers)
        {
            try
            {
                GamePlayerCount = GetPlayerCountFromSettings(countOfPlayers);
                GameGridSize = GetGridSizeFromSettings(gridSize);

                if (GamePlayerCount <= 0)
                {
                    GamePlayerCount = 2;
                }
                if(GameGridSize <= 0)
                {
                    GameGridSize = 25;
                }



                    // Default player count from settings



            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
        }
       
        public void Start()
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
            Console.Clear();
            GamePlay = new GamePlay(players);
        }

        public void PlayGame()
        {
            // This method would handle the main game loop, player turns, and game logic
            // For example, players take turns shooting at each other's grids
            // and checking for hits or misses.
            Console.Clear();
           
            DisplayIntro();


            DisplayStatus(1);
            // Implement game logic here
            Fight();


            Console.Clear();

        }
        private void Fight()
        {
            int round = 1;
            //DisplayStatus(round);
            while (!GamePlay.IsGameOver())
            {
                
                foreach (var player in GamePlay.Players)
                {
                    UserManager.GreetUserForTurn(player.UserName);
                    UserModel opponent = null;
                    bool isHit = false;
                    string resultMessage = string.Empty;
                    if (player.RemainingFleet.Count > 0)
                    {
                        // Player takes their turn
                        //Console.WriteLine($"{player.UserName}, it's your turn!");
                        // Here you would implement the logic for the player to take a shot
                        // For example, ask for input and process the shot
                        if(GamePlay.Players.Count > 2)
                        {
                            //Get the opponent to attack from user  
                            UserManager.AskForPlayerToAttack(GamePlay.RemainingPlayers.Select(x => x.UserName));
                            string opponentName = Console.ReadLine();
                            opponent = GamePlay.RemainingPlayers.FirstOrDefault(p => p.UserName.Equals(opponentName, StringComparison.OrdinalIgnoreCase));
                            UserManager.OpponentFound(opponent.UserName);
                            UserManager.YouCanAttackOpponent(opponent.UserName);
                            Console.Clear();
                        }
                        else
                        {
                            opponent = GamePlay.RemainingPlayers.FirstOrDefault(p => p != player);
                            

                            if (opponent == null)
                            {
                                Console.WriteLine("No valid opponent found. It looks like you WON!!!");
                                Thread.Sleep(3000);
                                break;
                            }
                            else
                            {
                                UserManager.YouCanAttackOpponent(opponent.UserName);
                            }
                        }

                        //Make method to retrieve opponent's gridspot
                        GridSpotModel opponentsSpot = GetValidShotFromAttacker(player, opponent);
                        isHit = player.AttackOpponent(opponent, opponentsSpot);

                        //Now let the user know if they hit or missed
                        //Display the opponent's grid with the shot result maybe?
                        //You probably wanted to display the opponent's grid with missed and hit shot prior to the attack

                        resultMessage = UserManager.DisplayHitOrMiss(opponentsSpot.Location, isHit);
                    }
                    else
                    {
                        Console.WriteLine($"{player.UserName} has no remaining ships. Skipping turn.");
                        Thread.Sleep(3000);
                        Console.Clear();
                        continue;
                    }
                    Console.WriteLine(resultMessage);
                    Thread.Sleep(3000);
                    Console.Clear();
                }
                round++;
                Console.Clear();
                DisplayStatus(round);
            }

            var winner = GamePlay.Players.FirstOrDefault(p => p.RemainingFleet.Count > 0);
            DisplayWinner(winner, round);
        }

        private void DisplayWinner(UserModel winner, int rounds)
        {
            Console.WriteLine($"Congratulations {winner.UserName}!!!  You Won in the {rounds}th round!!! ");
        }

        private static GridSpotModel GetValidShotFromAttacker(UserModel attacker, UserModel opponent)
        {
            string shotLocation = string.Empty;
            bool isValid = false;
            bool isAttackable = false;
            bool isAnAnswer = false;
            string message = string.Empty;
            do
            {
                Console.Clear();
               string messageToAttacker = UserManager.AskForShotLocation(attacker, opponent);

                Console.WriteLine(messageToAttacker);
                shotLocation = Console.ReadLine();
                isAnAnswer = !string.IsNullOrEmpty(shotLocation);
                if (isAnAnswer)
                {
                    isValid = opponent.UserGrid.IsValidSpot(shotLocation);
                    if (isValid) 
                    {
                        isAttackable = opponent.UserGrid.IsLocationAttackable(shotLocation);
                        

                    }

                }
                
                
                message = UserManager.FeedbackOnChoiceOfAttack(isAnAnswer, isAttackable, isValid);
                Console.WriteLine(message);
            } while (!isValid || !isAnAnswer || !isAttackable);

            var  spot  = opponent.UserGrid.GetGridSpot(shotLocation);
            
            return spot;
        }

        private void DisplayIntro() 
        {
            foreach (var line in UserManager.Intro())
            {
                Console.WriteLine(line);
                if (line.Length > 40)
                {
                    Thread.Sleep(2000); // Longer lines take more time to read
                }
                else
                {
                    Thread.Sleep(1000); // Shorter lines take less time to read
                }
                Console.Clear();
            }


        }
        private void DisplayStatus(int round)
        {
            Console.WriteLine(GamePlay.DisplayGameStatus(round));
            Thread.Sleep(5000); // Pause for 10 seconds to allow players to read the status
            Console.Clear();
        }
        public UserModel InitializeAPlayer()
        {
            Console.WriteLine(UserManager.AskForName());
            string usersName = Console.ReadLine();
            // Validate name input
            // Ensure the name is not empty and does not contain invalid characters
            //Ensure name is unique among players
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
                    else if (!player.UserGrid.IsValidSpot(new GridSpotModel(shipLocation)))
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
                GridSpotModel spot = new GridSpotModel(location);
                player.PlaceShip(spot);
            }
            Console.Clear();
            return player;
            
        }
        private int GetPlayerCountFromSettings(string playerCount)
        {
            // This method can be used to retrieve the player count from settings if needed
            if (int.TryParse(playerCount, out int result))
            {
                
            }
            else
            {
                result = 0;
                throw new InvalidOperationException("Invalid player count in settings.");
                
            }
            return result;
        }
        private int GetGridSizeFromSettings(string gridSize)
        {
            // This method can be used to retrieve the grid size from settings if needed
            if (int.TryParse(gridSize, out int result))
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
