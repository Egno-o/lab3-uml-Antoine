using System;

namespace Lab3MarioParty
{
    public class MarioPartyPlayer
    {
        // Properties with getters and setters
        public string Name { get; set; }
        public string Character { get; set; }
        public int Coins { get; set; }
        public int Stars { get; set; }

        // Constructor
        public MarioPartyPlayer(string name, string character)
        {
            Name = name;
            Character = character;
            Coins = 10;
            Stars = 0;
        }

        // Method to roll a dice
        public int RollDice()
        {
            int result = Random.Shared.Next(1, 11);

            Console.WriteLine($"{Name} rolled a {result}!");

            return result;
        }

        // Method to earn coins
        public void EarnCoins(int amount)
        {
            Coins += amount;

            Console.WriteLine($"{Name} earned {amount} coins!");
        }

        // Method to buy a star
        public void BuyStar()
        {
            if (Coins >= 20)
            {
                Coins -= 20;
                Stars++;

                Console.WriteLine($"{Name} bought a star!");
            }
            else
            {
                Console.WriteLine($"{Name} does not have enough coins!");
            }
        }

        // Method to display player information
        public void DisplayInfo()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Player: {Name}");
            Console.WriteLine($"Character: {Character}");
            Console.WriteLine($"Coins: {Coins}");
            Console.WriteLine($"Stars: {Stars}");
            Console.WriteLine("----------------------------");
        }
    }
}