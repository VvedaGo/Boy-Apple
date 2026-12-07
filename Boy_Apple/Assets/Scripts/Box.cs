using UnityEngine;

public sealed class Box : MonoBehaviour
{
    private const string FloorTag = "Floor";
    [SerializeField, Min(0f)] private float _cleanupDelay = 0.06f;
    private bool _cleanupScheduled;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_cleanupScheduled || !collision.gameObject.CompareTag(FloorTag))
            return;

        _cleanupScheduled = true;
        Destroy(gameObject, _cleanupDelay);
    }
}
