using System;
using System.Collections.Generic;
using System.Linq;
using Kit;

namespace NumberWizardUI
{
    public enum Step { Title, Asking, Lost, Won }

    public enum Choice { Start, Lower, Higher, Yes, Again }

    /// <summary>One game from the title to the end, with all a look needs to draw it.</summary>
    public sealed class Stage
    {
        /// <summary>The year of the first version. The dial shows it on the title.</summary>
        public const int FirstYear = 2018;

        /// <summary>How long a new screen ignores the player, so a second tap on the last one does not answer it.</summary>
        public const float Rest = 0.4f;

        private const float CutFor = 0.7f;

        private readonly Glide low = new Glide(CutFor), high = new Glide(CutFor), hand = new Glide(CutFor);
        private readonly Dice dice;

        public readonly Words Words;
        /// <summary>True when the player asked the system for reduced motion.</summary>
        public readonly bool Calm;

        public readonly Odometer Digits = new Odometer(FirstYear);

        public Wizard Wizard { get; private set; }
        public Step Step { get; private set; }
        /// <summary>Seconds since this step began.</summary>
        public float Age { get; private set; }
        /// <summary>Seconds since the page opened.</summary>
        public float Clock { get; private set; }

        public Layout Layout { get; private set; }
        /// <summary>True for a player who uses a finger, false for one with keys or a mouse.</summary>
        public bool Touch { get; set; }
        public bool Muted { get; set; }

        /// <summary>The numbers that are left, as shares of the dial.</summary>
        public float Low => low.Now;
        public float High => high.Now;
        /// <summary>Where the guess is on the dial.</summary>
        public float Hand => hand.Now;

        /// <summary>How far the buttons of this screen have come in. They work from 1.</summary>
        public float ButtonShare => Curve.Seg(Age, 0f, Rest);

        /// <summary>The headline of this screen, and the line under it.</summary>
        public string Title => Step == Step.Won ? Words.Won : Step == Step.Lost ? Words.Lost : Words.Question;
        public string Line
        {
            get
            {
                switch (Step)
                {
                    case Step.Title: return string.Format(Words.Pick, Wizard.Lowest, Wizard.Highest);
                    case Step.Asking: return string.Format(Words.Left, Wizard.GuessesLeft);
                    case Step.Lost: return Words.LostLine;
                    default: return Words.WonLine;
                }
            }
        }

        public Stage(in Field field, Words words, uint seed, bool calm)
        {
            Layout = new Layout(field);
            Words = words;
            Calm = calm;
            dice = new Dice(seed);
            Wizard = new Wizard(dice);
            ShowWhatIsLeft();
        }

        public void Resize(in Field field) => Layout = new Layout(field);

        public IReadOnlyList<Button<Choice>> Buttons
        {
            get
            {
                switch (Step)
                {
                    case Step.Title:
                        return new[] { new Button<Choice>(Choice.Start, Words.Start, Layout.Main, main: true) };
                    case Step.Asking:
                        return new[]
                        {
                            new Button<Choice>(Choice.Lower, Words.Lower, Layout.Left),
                            new Button<Choice>(Choice.Higher, Words.Higher, Layout.Right),
                            new Button<Choice>(Choice.Yes, Words.Yes, Layout.Main, main: true),
                        };
                    default:
                        return new[] { new Button<Choice>(Choice.Again, Step == Step.Won ? Words.Back : Words.TryAgain, Layout.Main, main: true) };
                }
            }
        }

        /// <summary>What Enter does here.</summary>
        public Choice MainChoice => Buttons.First(button => button.Main).Choice;

        public void Advance(float dt)
        {
            Clock += dt;
            Age += dt;
            low.Tick(dt);
            high.Tick(dt);
            hand.Tick(dt);
            Digits.Tick(dt);
        }

        /// <returns>False when the choice does not fit the screen, or comes too soon.</returns>
        public bool Choose(Choice choice)
        {
            if (ButtonShare < 1f) return false;
            switch (Step, choice)
            {
                case (Step.Title, Choice.Start):
                    Enter(Step.Asking);
                    break;
                case (Step.Asking, Choice.Lower):
                    Wizard.Lower();
                    break;
                case (Step.Asking, Choice.Higher):
                    Wizard.Higher();
                    break;
                case (Step.Asking, Choice.Yes):
                    Enter(Step.Lost);
                    break;
                case (Step.Lost, Choice.Again):
                case (Step.Won, Choice.Again):
                    Wizard = new Wizard(dice);
                    Enter(Step.Title);
                    break;
                default:
                    return false;
            }
            if (Wizard.Beaten) Enter(Step.Won);
            Digits.Show(Step == Step.Title ? FirstYear : Wizard.Guess);
            ShowWhatIsLeft();
            return true;
        }

        /// <summary>The game as JSON, for tools/play.mjs.</summary>
        public string Describe(in View view) =>
            FormattableString.Invariant($"{{\"step\":\"{Step}\",\"guess\":{Wizard.Guess},\"left\":{Wizard.GuessesLeft},\"ready\":{(ButtonShare < 1f ? "false" : "true")},") +
            $"\"title\":{Probe.Quote(Title)},{Probe.Size(Layout.Field)},\"buttons\":{Probe.Buttons(Buttons, view)}}}";

        private void Enter(Step step)
        {
            Step = step;
            Age = 0f;
        }

        private void ShowWhatIsLeft()
        {
            const float all = Wizard.Highest - Wizard.Lowest + 1f;
            low.To((Wizard.Low - Wizard.Lowest) / all);
            high.To((Wizard.High - Wizard.Lowest + 1) / all);
            hand.To(Step == Step.Title ? 0.5f : (Wizard.Guess - Wizard.Lowest + 0.5f) / all);
        }
    }
}
