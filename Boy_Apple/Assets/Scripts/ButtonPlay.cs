using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class ButtonPlay : MonoBehaviour
{
    private const string GameScene = "Game";

    [SerializeField] private Text _scoreLabel;
    [SerializeField] private GameObject StartPanel;
    [SerializeField] private GameObject Difficilt;

    private readonly GamePreferences _preferences = new GamePreferences();

    private void Awake()
    {
        Time.timeScale = 1f;
        if (_scoreLabel != null)
            _scoreLabel.text = _preferences.BestScore.ToString();
    }

    public void StartScene()
    {
        if (StartPanel != null)
            StartPanel.SetActive(false);
        if (Difficilt != null)
            Difficilt.SetActive(true);
    }

    public void EasyLevel() => LoadGame(Difficulty.Easy);
    public void NormalLevel() => LoadGame(Difficulty.Normal);
    public void HardLevel() => LoadGame(Difficulty.Hard);

    private void LoadGame(Difficulty difficulty)
    {
        _preferences.SaveDifficulty(difficulty);
        SceneManager.LoadScene(GameScene);
    }
}
