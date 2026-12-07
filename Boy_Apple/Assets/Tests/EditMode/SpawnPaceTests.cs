using NUnit.Framework;

public sealed class SpawnPaceTests
{
    [TestCase(0, 18f)]
    [TestCase(5, 13f)]
    [TestCase(16, 2f)]
    [TestCase(99, 2f)]
    [TestCase(-5, 18f)]
    public void ScoreChangesCadenceWithoutStoppingSpawns(int score, float expected)
    {
        var pace = new SpawnPace(18f, Difficulty.Normal);

        Assert.That(pace.GetInterval(score), Is.EqualTo(expected));
    }

    [TestCase(Difficulty.Easy, 3.0f)]
    [TestCase(Difficulty.Normal, 2.0f)]
    [TestCase(Difficulty.Hard, 1.5f)]
    public void DifficultyControlsHazardPhase(Difficulty difficulty, float expected)
    {
        var pace = new SpawnPace(10f, difficulty);

        pace.Advance();

        Assert.That(pace.GetHazardTime(10f), Is.EqualTo(expected).Within(0.001f));
    }

    [Test]
    public void HazardRemainsInsideEveryCycle()
    {
        var pace = new SpawnPace(18f, Difficulty.Easy);

        for (int cycle = 0; cycle < 100; cycle++)
        {
            float interval = pace.GetInterval(cycle);
            Assert.That(pace.GetHazardTime(interval), Is.GreaterThan(0f).And.LessThan(interval));
            pace.Advance();
        }
    }
}
