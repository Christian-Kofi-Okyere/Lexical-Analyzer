/*
* Christian OKyere
* 10/02/2024
* Programming Language: c#
* The program is a guessing game where the user inputs their guesses through the console. 
* It provides hints until the correct number is guessed by the user.
*/

using System;

class Program
{
   static void Main()
   {
       // Generate a random number between 1 and 100
       Random random = new Random(); // Initialize Random object
       int randomNumber = random.Next(1, 101); // Generate random number between 1 and 100

       Console.WriteLine("Welcome to the Number Guessing Game!");
       Console.WriteLine("I've selected a random number between 1 and 100.");
       Console.WriteLine("Try to guess the number.");

       int guess; // Variable to store user's guess
       int attempts = 0; // Initialize attempts counter
       bool guessedCorrectly = false; // Flag to track if the user guessed the correct number

       // Main game loop
       do
       {
           Console.Write("Enter your guess (1-100): "); // Prompt the user to enter a guess
           guess = Convert.ToInt32(Console.ReadLine()); // Read user input
           attempts++; // Increment attempts counter

           // Check if the guess matches the random number
           if (guess == randomNumber)
           {
               guessedCorrectly = true; // Set flag to true if guess is correct
           }
           // Provide feedback to the user if the guess is too low
           else if (guess < randomNumber)
           {
               Console.WriteLine("Too low! Try again.");
           }
           // Provide feedback to the user if the guess is too high
           else
           {
               Console.WriteLine("Too high! Try again.");
           }
       } while (!guessedCorrectly); // Continue looping until the correct number is guessed

       // Display a congratulatory message to the user upon guessing the correct number
       Console.WriteLine("Congratulations! You guessed the number {0} in {1} attempts.", randomNumber, attempts);

       Console.ReadKey(); // Wait for user input before closing the console window
   }
}