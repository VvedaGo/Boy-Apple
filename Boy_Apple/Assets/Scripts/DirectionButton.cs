using UnityEngine;
using UnityEngine.EventSystems;

public abstract class DirectionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private PlayerController _player;
    private int? _pointerId;

    protected abstract int Direction { get; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_pointerId.HasValue || _player == null || eventData.button != PointerEventData.InputButton.Left)
            return;

        _pointerId = eventData.pointerId;
        _player.SetTouchDirection(Direction, true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_pointerId == eventData.pointerId)
            Release();
    }

    public void OnPointerExit(PointerEventData eventData) => OnPointerUp(eventData);
    private void OnDisable() => Release();
    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            Release();
    }

    private void Release()
    {
        if (!_pointerId.HasValue)
            return;

        _pointerId = null;
        if (_player != null)
            _player.SetTouchDirection(Direction, false);
    }
}
