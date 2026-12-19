using UnityEngine;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _minHeight = -3f;
    [SerializeField] private float _maxHeight = 5f;
    [SerializeField] private float _minPosition = -7f;
    [SerializeField] private float _maxPosition = 7f;
    [SerializeField] private  Rigidbody2D  _rigidbody;

    private float _rotationPlayer = 180f;
    private Vector2 _moveDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        MoveInput();
        RotationPlayer();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MoveInput()
    {
        float moveX = _inputReader.MoveHorizontal;
        float moveY = _inputReader.MoveVertical;

        _moveDirection = new Vector2(moveX, moveY).normalized;
    }

    private void MovePlayer()
    {
        Vector2 velocity = _moveDirection * _speed;
        Vector2 position = transform.position;

        if (position.x <= _minPosition && velocity.x < 0f)
            velocity.x = 0f;

        if(position.x >= _maxPosition && velocity.x > 0f)
            velocity.x = 0f;

        if (position.y <= _minHeight && velocity.y < 0f)
            velocity.y = 0f;

        if(position.y >= _maxHeight &&  velocity.y > 0f)
            velocity.y = 0f;

        _rigidbody.linearVelocity = velocity;
    }

    private void RotationPlayer()
    {
        if (_moveDirection.x < 0f)
            transform.rotation = Quaternion.Euler(0f, _rotationPlayer, 0f);
        else if (_moveDirection.x > 0f)
            transform.rotation = Quaternion.identity;
    }
}
