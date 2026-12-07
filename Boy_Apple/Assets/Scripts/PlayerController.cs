using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(AudioSource))]
public sealed class PlayerController : MonoBehaviour
{
    private const string AppleTag = "Apple";
    private const string BoxTag = "Box";
    private const string RunningParameter = "isRunning";

    [SerializeField, Min(0f)] private float _speed = 8f;
    [SerializeField] private AudioClip clip;
    [SerializeField] private Text _scoreLabel;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private Death _death;

    private readonly GamePreferences _preferences = new GamePreferences();
    private Rigidbody2D _body;
    private Animator _animator;
    private AudioSource _audio;
    private int _runningHash;
    private float _facingScale;
    private int _score;
    private int _keyboardDirection;
    private bool _leftHeld;
    private bool _rightHeld;
    private bool _ended;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _audio = GetComponent<AudioSource>();
        _runningHash = Animator.StringToHash(RunningParameter);
        _facingScale = Mathf.Abs(transform.localScale.x);
        UpdateScore();
    }

    private void Update()
    {
        bool left = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        bool right = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
        _keyboardDirection = (right ? 1 : 0) - (left ? 1 : 0);
    }

    private void FixedUpdate()
    {
        int touchDirection = (_rightHeld ? 1 : 0) - (_leftHeld ? 1 : 0);
        int direction = _leftHeld || _rightHeld ? touchDirection : _keyboardDirection;
        _body.velocity = new Vector2(direction * _speed, _body.velocity.y);
        _animator.SetBool(_runningHash, direction != 0);

        if (direction == 0)
            return;

        Vector3 scale = transform.localScale;
        scale.x = direction * _facingScale;
        transform.localScale = scale;
    }

    public void SetTouchDirection(int direction, bool held)
    {
        if (direction < 0)
            _leftHeld = held;
        else if (direction > 0)
            _rightHeld = held;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_ended)
            return;

        GameObject target = collision.gameObject;
        if (target.CompareTag(AppleTag) && target.activeInHierarchy)
        {
            target.SetActive(false);
            Destroy(target);
            if (clip != null)
                _audio.PlayOneShot(clip);

            _score++;
            UpdateScore();
            return;
        }

        if (!target.CompareTag(BoxTag))
            return;

        _ended = true;
        _preferences.SaveBestScore(_score);
        if (_death != null)
            _death.DeathPlayer();
        else if (_spawner != null)
            _spawner.enabled = false;

        gameObject.SetActive(false);
    }

    private void UpdateScore()
    {
        if (_scoreLabel != null)
            _scoreLabel.text = _score.ToString();
        if (_spawner != null)
            _spawner.SetScore(_score);
    }
}
