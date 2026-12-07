using UnityEngine;

public sealed class GamePreferences
{
    private const string BestScoreKey = "s2d3d11";
    private const string DifficultyKey = "difficult";

    public int BestScore => PlayerPrefs.GetInt(BestScoreKey);

    public Difficulty SelectedDifficulty =>
        (Difficulty)Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey), (int)Difficulty.Easy, (int)Difficulty.Hard);

    public void SaveDifficulty(Difficulty difficulty)
    {
        PlayerPrefs.SetInt(DifficultyKey, (int)difficulty);
        PlayerPrefs.Save();
    }

    public void SaveBestScore(int score)
    {
        if (score <= BestScore)
            return;

        PlayerPrefs.SetInt(BestScoreKey, score);
        PlayerPrefs.Save();
    }
}
