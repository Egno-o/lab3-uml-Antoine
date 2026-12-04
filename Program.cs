using System;

namespace Lab3MarioParty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Super Mario Party Jamboree ===");
            Console.WriteLine();

            // Create two player objects
            MarioPartyPlayer player1 =
                new MarioPartyPlayer("Player 1", "Mario");

            MarioPartyPlayer player2 =
                new MarioPartyPlayer("Player 2", "Luigi");

            // Display initial information
            player1.DisplayInfo();
            player2.DisplayInfo();

            // Player 1's turn
            Console.WriteLine("=== Player 1's Turn ===");

            player1.RollDice();
            player1.EarnCoins(15);
            player1.BuyStar();

            // Player 2's turn
            Console.WriteLine("=== Player 2's Turn ===");

            player2.RollDice();
            player2.EarnCoins(5);
            player2.BuyStar();

            // Display final results
            Console.WriteLine();
            Console.WriteLine("=== Final Results ===");

            player1.DisplayInfo();
            player2.DisplayInfo();
        }
    }
}