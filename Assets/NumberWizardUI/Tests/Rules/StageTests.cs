using System.Collections.Generic;
using System.Linq;
using Kit;
using NumberWizardUI;
using NUnit.Framework;

public class StageTests
{
    private static Stage New(Words words = null) => new Stage(Field.Fit(390f, 844f), words ?? Words.En, seed: 7, calm: false);

    private static Stage Asking()
    {
        var stage = New();
        Choose(stage, Choice.Start);
        return stage;
    }

    private static void Choose(Stage stage, params Choice[] choices)
    {
        foreach (var choice in choices)
        {
            stage.Advance(1f);
            Assert.That(stage.Choose(choice), Is.True, $"{choice} on {stage.Step}");
        }
    }

    [Test]
    public void ThePlayerWinsWhenFourGuessesMiss()
    {
        var stage = Asking();
        Choose(stage, Choice.Higher, Choice.Higher, Choice.Higher);
        Assert.That((stage.Step, stage.Line), Is.EqualTo((Step.Asking, "Guesses left after this one: 0")));

        Choose(stage, Choice.Higher);
        Assert.That((stage.Step, stage.Title), Is.EqualTo((Step.Won, "CONGRATULATIONS!")));

        Choose(stage, Choice.Again);
        Assert.That((stage.Step, stage.Wizard.GuessesLeft), Is.EqualTo((Step.Title, 3)));
    }

    [Test]
    public void TheComputerWinsWhenItNamesTheNumber()
    {
        var stage = Asking();
        Choose(stage, Choice.Lower, Choice.Yes);

        Assert.That(stage.Step, Is.EqualTo(Step.Lost));
    }

    [Test]
    public void ASecondTapOnTheTitleDoesNotAnswerTheFirstGuess()
    {
        var stage = Asking();
        stage.Advance(0.1f);

        Assert.That(stage.Choose(Choice.Yes), Is.False);
        Assert.That(stage.Step, Is.EqualTo(Step.Asking));
    }

    [Test]
    public void AChoiceFromAnotherScreenDoesNothing()
    {
        var stage = Asking();
        stage.Advance(1f);

        Assert.That(stage.Choose(Choice.Again), Is.False);
        Assert.That(stage.Choose(Choice.Start), Is.False);
        Assert.That(stage.Wizard.GuessesLeft, Is.EqualTo(3));
    }

    [Test]
    public void EveryScreenShowsTheButtonsItAnswersTo()
    {
        Assert.That(ChoicesOn(New()), Is.EqualTo(new[] { Choice.Start }));
        var stage = Asking();
        Assert.That(ChoicesOn(stage), Is.EqualTo(new[] { Choice.Lower, Choice.Higher, Choice.Yes }));
        Choose(stage, Choice.Yes);
        Assert.That(ChoicesOn(stage), Is.EqualTo(new[] { Choice.Again }));
    }

    private static IEnumerable<Choice> ChoicesOn(Stage stage) => stage.Buttons.Select(button => button.Choice);
}
