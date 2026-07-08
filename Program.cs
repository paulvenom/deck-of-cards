using System;
using System.Collections.Generic;

//Default value for While loop
bool Continue = true;

var cards = new List<string>();

// Clubs
cards.Add("2 of Clubs");
cards.Add("3 of Clubs");
cards.Add("4 of Clubs");
cards.Add("5 of Clubs");
cards.Add("6 of Clubs");
cards.Add("7 of Clubs");
cards.Add("8 of Clubs");
cards.Add("9 of Clubs");
cards.Add("10 of Clubs");
cards.Add("Jack of Clubs");
cards.Add("Queen of Clubs");
cards.Add("King of Clubs");
cards.Add("Ace of Clubs");

//Diamonds
cards.Add("2 of Diamonds");
cards.Add("3 of Diamonds");
cards.Add("4 of Diamonds");
cards.Add("5 of Diamonds");
cards.Add("6 of Diamonds");
cards.Add("7 of Diamonds");
cards.Add("8 of Diamonds");
cards.Add("9 of Diamonds");
cards.Add("10 of Diamonds");
cards.Add("Jack of Diamonds");
cards.Add("Queen of Diamonds");
cards.Add("King of Diamonds");
cards.Add("Ace of Diamonds");

//Hearts
cards.Add("2 of Hearts");
cards.Add("3 of Hearts");
cards.Add("4 of Hearts");
cards.Add("5 of Hearts");
cards.Add("6 of Hearts");
cards.Add("7 of Hearts");
cards.Add("8 of Hearts");
cards.Add("9 of Hearts");
cards.Add("10 of Hearts");
cards.Add("Jack of Hearts");
cards.Add("Queen of Hearts");
cards.Add("King of Hearts");
cards.Add("Ace of Hearts");

//Spades
cards.Add("2 of Spades");
cards.Add("3 of Spades");
cards.Add("4 of Spades");
cards.Add("5 of Spades");
cards.Add("6 of Spades");
cards.Add("7 of Spades");
cards.Add("8 of Spades");
cards.Add("9 of Spades");
cards.Add("10 of Spades");
cards.Add("Jack of Spades");
cards.Add("Queen of Spades");
cards.Add("King of Spades");
cards.Add("Ace of Spades");

//List Index Range
int minIndex = 0;
int maxIndex = 51;

//While loop to draw a card multiple times
while (Continue)
{

//Random number generator
//Random random = new Random();

int randomIndex = Random.Shared.Next(minIndex, maxIndex + 1);

string selectedCard = cards[randomIndex];

//Prompt the user to draw a card
Console.WriteLine("Press any button to draw a card from the deck...");
Console.ReadKey();

//Return the card that was drawn
Console.WriteLine($"You drew the {selectedCard}!");
Console.ReadKey();

bool isValidInput = false;

//While loop to ensure valid input
while (!isValidInput)
  {

    Console.Write("Would you like to draw another card? (Y/n) ");
    string input = Console.ReadLine()?.Trim().ToLower();

    if (input == "y" || input == "yes")
    {
        Console.WriteLine("Reshuffling the deck...");
        Console.ReadKey();
        isValidInput = true;
    }
    else if (input == "n" || input == "no")
    {
        Console.WriteLine("See You Later!");
        Continue = false;
        isValidInput = true;
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter yes or no.");
    }

  }

}