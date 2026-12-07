using System;

public sealed class SpawnPace
{
    private const float MinInterval = 2f;
    private const float IntervalDecrease = 1f;
    private const float FirstHazardPortion = 0.1f;
    private const float MaxHazardPortion = 0.95f;

    private readonly float _startingInterval;
    private readonly float _hazardStep;
    private float _hazardPortion = FirstHazardPortion;

    public SpawnPace(float startingInterval, Difficulty difficulty)
    {
        _startingInterval = Math.Max(MinInterval, startingInterval);
        switch (difficulty)
        {
            case Difficulty.Hard:
                _hazardStep = 0.05f;
                break;
            case Difficulty.Normal:
                _hazardStep = 0.1f;
                break;
            default:
                _hazardStep = 0.2f;
                break;
        }
    }

    public float GetInterval(int score) =>
        Math.Max(MinInterval, _startingInterval - Math.Max(0, score) * IntervalDecrease);

    public float GetHazardTime(float interval) => interval * _hazardPortion;

    public void Advance()
    {
        _hazardPortion += _hazardStep;
        if (_hazardPortion > MaxHazardPortion)
            _hazardPortion = FirstHazardPortion;
    }
}
