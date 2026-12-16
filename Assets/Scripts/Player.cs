using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float moveSpeed = 1f;
    private Rigidbody2D _rigidbody;
    private Vector2 _position;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _position = Vector2.zero;
        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.isPressed) _position.y += 1f;
        if (Keyboard.current.sKey.isPressed) _position.y -= 1f;
        if (Keyboard.current.aKey.isPressed) _position.x -= 1f;
        if (Keyboard.current.dKey.isPressed) _position.x += 1f;

        _rigidbody.linearVelocity = _position.normalized * moveSpeed;
    }
}