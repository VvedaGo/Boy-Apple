using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Death : MonoBehaviour
{
    private const string MenuScene = "Menu";
    private const string GameScene = "Game";

    [SerializeField] private GameObject deathImage;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject reset;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private PauseButton _pause;
    [SerializeField, Min(0f)] private float _fadeSeconds = 0.65f;
    private bool _ended;

    private void Awake()
    {
        SetButtonsVisible(false);
    }

    public void ClickMenu() => Load(MenuScene);
    public void ClickReset() => Load(GameScene);

    public void DeathPlayer()
    {
        if (_ended)
            return;

        _ended = true;
        if (_pause != null)
            _pause.enabled = false;
        if (_spawner != null)
            _spawner.enabled = false;

        if (deathImage == null)
        {
            SetButtonsVisible(true);
            return;
        }

        GameObject overlay = Instantiate(deathImage, new Vector3(0f, 2f, 2f), Quaternion.identity);
        if (overlay.TryGetComponent(out SpriteRenderer renderer))
            StartCoroutine(FadeIn(renderer));
        else
            SetButtonsVisible(true);
    }

    private IEnumerator FadeIn(SpriteRenderer renderer)
    {
        Color color = renderer.color;
        float elapsed = 0f;
        while (elapsed < _fadeSeconds)
        {
            color.a = Mathf.Clamp01(elapsed / _fadeSeconds);
            renderer.color = color;
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }

        color.a = 1f;
        renderer.color = color;
        SetButtonsVisible(true);
    }

    private void SetButtonsVisible(bool visible)
    {
        if (menu != null)
            menu.SetActive(visible);
        if (reset != null)
            reset.SetActive(visible);
    }

    private void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}
