using UnityEngine;

public sealed class Spawner : MonoBehaviour
{
    private const float LegacyTickSeconds = 0.02f;
    private const float InitialBoxGravity = 0.5f;
    private const float MaxBoxGravity = 1.05f;
    private const float GravityStep = 0.05f;
    private const float SpawnLifetime = 30f;

    [SerializeField] private GameObject box;
    [SerializeField] private GameObject apple;
    [SerializeField, Min(1)] private int reload = 900;
    [SerializeField, Min(0f)] private float _spawnHalfWidth = 8f;
    [SerializeField] private float _spawnHeight = 8f;

    private SpawnPace _pace;
    private float _elapsed;
    private float _cycleLength;
    private float _hazardTime;
    private float _boxGravity = InitialBoxGravity;
    private int _score;
    private bool _hazardSpawned;

    private void Awake()
    {
        if (box == null || apple == null)
        {
            Debug.LogError("Assign both spawn prefabs.", this);
            enabled = false;
            return;
        }

        _pace = new SpawnPace(reload * LegacyTickSeconds, new GamePreferences().SelectedDifficulty);
        BeginCycle();
    }

    public void SetScore(int score) => _score = score;

    private void FixedUpdate()
    {
        _elapsed += Time.fixedDeltaTime;

        if (!_hazardSpawned && _elapsed >= _hazardTime)
        {
            _hazardSpawned = true;
            GameObject hazard = Spawn(box);
            if (hazard.TryGetComponent(out Rigidbody2D body))
                body.gravityScale = _boxGravity;

            _boxGravity = Mathf.Min(MaxBoxGravity, _boxGravity + GravityStep);
        }

        if (_elapsed < _cycleLength)
            return;

        Spawn(apple);
        _elapsed -= _cycleLength;
        _pace.Advance();
        BeginCycle();
    }

    private void BeginCycle()
    {
        _cycleLength = _pace.GetInterval(_score);
        _hazardTime = _pace.GetHazardTime(_cycleLength);
        _hazardSpawned = false;
    }

    private GameObject Spawn(GameObject prefab)
    {
        float x = Random.Range(-_spawnHalfWidth, _spawnHalfWidth);
        GameObject item = Instantiate(prefab, new Vector3(x, _spawnHeight, 0f), Quaternion.identity);
        Destroy(item, SpawnLifetime);
        return item;
    }
}
