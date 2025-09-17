using System;
using System.Collections.Generic;

class Dice
{
    private Random _random = new Random();

    public int Roll()
    {
        return _random.Next(1, 7); // Rolls a number between 1 and 6
    }
}

class Card
{
    public string Rank { get; set; }
    public string Suit { get; set; }

    public Card(string rank, string suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public override string ToString()
    {
        return $"{Rank} of {Suit}";
    }
}

class Deck
{
    private List<Card> _cards = new List<Card>();

    public Deck()
    {
        string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace" };
        string[] suits = { "Clubs", "Diamonds", "Hearts", "Spades" };

        foreach (string suit in suits)
        {
            foreach (string rank in ranks)
            {
                _cards.Add(new Card(rank, suit));
            }
        }

        Shuffle();
    }

    public void Shuffle()
    {
        Random rand = new Random();
        for (int i = 0; i < _cards.Count; i++)
        {
            int j = rand.Next(i, _cards.Count);
            var temp = _cards[i];
            _cards[i] = _cards[j];
            _cards[j] = temp;
        }
    }

    public Card Deal()
    {
        if (_cards.Count == 0) throw new InvalidOperationException("Deck is empty.");
        var card = _cards[0];
        _cards.RemoveAt(0);
        return card;
    }
}

class Program
{
    static void Main()
    {
        Dice dice = new Dice();
        int[] rolls = new int[4];
        bool tie = false;

        // Roll dice for each player and find the dealer
        for (int i = 0; i < 4; i++)
        {
            rolls[i] = dice.Roll();
            Console.WriteLine($"Player {i + 1} rolls {rolls[i]}");
        }

        // Check for tie and re-roll if necessary
        int dealerIndex = -1;
        while (dealerIndex == -1)
        {
            int highestRoll = Math.Max(Math.Max(rolls[0], rolls[1]), Math.Max(rolls[2], rolls[3]));
            List<int> tiedPlayers = new List<int>();

            for (int i = 0; i < 4; i++)
            {
                if (rolls[i] == highestRoll)
                    tiedPlayers.Add(i);
            }

            if (tiedPlayers.Count == 1)
            {
                dealerIndex = tiedPlayers[0];
            }
            else
            {
                Console.WriteLine("There's a tie! Rerolling...");
                // Re-roll the tied players
                foreach (var player in tiedPlayers)
                {
                    rolls[player] = dice.Roll();
                    Console.WriteLine($"Player {player + 1} rolls {rolls[player]}");
                }
            }
        }

        Console.WriteLine($"Player {dealerIndex + 1} is the dealer.");

        // Create and shuffle the deck
        Deck deck = new Deck();

        // Initialize players' hands
        List<List<Card>> hands = new List<List<Card>>()
        {
            new List<Card>(), new List<Card>(), new List<Card>(), new List<Card>()
        };

        // Deal the cards starting from the dealer
        int currentPlayer = dealerIndex;
        for (int i = 0; i < 52; i++)
        {
            hands[currentPlayer].Add(deck.Deal());
            currentPlayer = (currentPlayer + 1) % 4;  // Move to the next player in clockwise direction
        }

        // Print each player's hand
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"\nPlayer {i + 1}:");
            foreach (var card in hands[i])
            {
                Console.WriteLine(card);
            }
        }
    }
}
