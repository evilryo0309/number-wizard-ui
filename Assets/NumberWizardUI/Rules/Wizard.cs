using Kit;

namespace NumberWizardUI
{
    /// <summary>Looks for the player's number by picking at random from what is left, and gives up after four guesses.</summary>
    public sealed class Wizard
    {
        /// <summary>The numbers the player may pick from.</summary>
        public const int Lowest = 1, Highest = 1000;
        public const int Guesses = 4;

        private readonly Dice dice;

        /// <summary>The numbers it still picks from.</summary>
        public int Low { get; private set; } = Lowest;
        public int High { get; private set; } = Highest;

        public int Guess { get; private set; }
        /// <summary>How many guesses it has after this one.</summary>
        public int GuessesLeft { get; private set; } = Guesses;
        /// <summary>True when it has no guess left to make, or no number fits the answers.</summary>
        public bool Beaten { get; private set; }

        public Wizard(Dice dice)
        {
            this.dice = dice;
            NextGuess();
        }

        public void Lower()
        {
            High = Guess - 1;
            NextGuess();
        }

        public void Higher()
        {
            Low = Guess + 1;
            NextGuess();
        }

        private void NextGuess()
        {
            Beaten = GuessesLeft == 0 || Low > High;
            if (Beaten) return;
            Guess = Low + dice.Pick(High + 1 - Low);
            GuessesLeft--;
        }
    }
}
