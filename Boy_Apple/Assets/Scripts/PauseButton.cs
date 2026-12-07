using UnityEngine;
using UnityEngine.EventSystems;

public sealed class PauseButton : MonoBehaviour, IPointerClickHandler
{
    private const float PausedAlphaMultiplier = 0.57f;

    [SerializeField] private SpriteRenderer _background;
    [SerializeField] private AudioSource _music;
    private Color _previousColor;
    private bool _previousMute;
    private bool _paused;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Toggle();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
            Toggle();
    }

    private void OnDisable() => Resume();

    private void Toggle()
    {
        if (!isActiveAndEnabled)
            return;

        if (_paused)
        {
            Resume();
            return;
        }

        _paused = true;
        Time.timeScale = 0f;
        if (_background != null)
        {
            _previousColor = _background.color;
            Color dimmed = _previousColor;
            dimmed.a *= PausedAlphaMultiplier;
            _background.color = dimmed;
        }

        if (_music != null)
        {
            _previousMute = _music.mute;
            _music.mute = true;
        }
    }

    private void Resume()
    {
        if (!_paused)
            return;

        _paused = false;
        Time.timeScale = 1f;
        if (_background != null)
            _background.color = _previousColor;
        if (_music != null)
            _music.mute = _previousMute;
    }
}
