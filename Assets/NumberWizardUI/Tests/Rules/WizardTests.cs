using System.Collections.Generic;
using Kit;
using NumberWizardUI;
using NUnit.Framework;

public class WizardTests
{
    [Test]
    public void ItGuessesFourTimesAndThenIsBeaten()
    {
        var wizard = new Wizard(new Dice(1));
        for (var left = 3; left > 0; left--)
        {
            Assert.That((wizard.GuessesLeft, wizard.Beaten), Is.EqualTo((left, false)));
            wizard.Higher();
        }
        Assert.That((wizard.GuessesLeft, wizard.Beaten), Is.EqualTo((0, false)));

        wizard.Higher();
        Assert.That(wizard.Beaten, Is.True);
    }

    [Test]
    public void EveryGuessFitsTheAnswersBeforeIt()
    {
        for (uint seed = 0; seed < 300; seed++)
        {
            var number = (int)(seed * 37 % 1000) + 1;
            foreach (var (guess, low, high) in Hunt(seed, number)) Assert.That(guess, Is.InRange(low, high));
        }
    }

    [TestCase(Choice.Higher)]
    [TestCase(Choice.Lower)]
    public void ItNeverAsksForANumberThatWasTurnedDown(Choice answer)
    {
        for (uint seed = 0; seed < 3000; seed++)
        {
            var turnedDown = new HashSet<int>();
            for (var wizard = new Wizard(new Dice(seed)); !wizard.Beaten;)
            {
                Assert.That(turnedDown.Add(wizard.Guess), Is.True, $"it asked for {wizard.Guess} twice");
                if (answer == Choice.Higher) wizard.Higher();
                else wizard.Lower();
            }
        }
    }

    [Test]
    public void ItCanGuessBothEndsOfTheRange()
    {
        var firsts = new HashSet<int>();
        for (uint seed = 0; seed < 60000; seed++) firsts.Add(new Wizard(new Dice(seed)).Guess);

        Assert.That(firsts, Is.SupersetOf(new[] { 1, 1000 }));
        Assert.That(firsts, Has.Count.EqualTo(1000));
    }

    /// <summary>The guesses for a player who tells the truth, each with the range the answers leave.</summary>
    private static IEnumerable<(int Guess, int Low, int High)> Hunt(uint seed, int number)
    {
        int low = 1, high = 1000;
        for (var wizard = new Wizard(new Dice(seed)); !wizard.Beaten;)
        {
            yield return (wizard.Guess, low, high);
            if (wizard.Guess == number) yield break;
            if (number > wizard.Guess)
            {
                low = wizard.Guess + 1;
                wizard.Higher();
            }
            else
            {
                high = wizard.Guess - 1;
                wizard.Lower();
            }
        }
    }
}
