// See https://aka.ms/new-console-template for more information
//Rock,scissors,paper 
using System.ComponentModel.Design;

Console.WriteLine("First player's choice");
string player1 = Console.ReadLine();
Console.WriteLine("Second player's choice");
string player2 = Console.ReadLine();
if (player1 == player2)
    Console.WriteLine("Draw");
else if (player1 == "scissors" && player2 == "paper")
    Console.WriteLine("Player1 wins");
else if (player1 == "rock" && player2 == "scissors")
    Console.WriteLine("Player1 wins");
else if (player1 == "paper" && player2 == "rock")
    Console.WriteLine("Player1 wins");
else if (player1 == "scissors" && player2 == "rock")
    Console.WriteLine("Player 2 wins");
else if (player1 == "rock" && player2 == "paper")
    Console.WriteLine("Player 2 wins");
else if (player1 == "paper" && player2 == "scissors")
    Console.WriteLine("Player 2 wins");
else
    Console.WriteLine("Invalid input");


