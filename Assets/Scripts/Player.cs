using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Data.Common;

public class Player : MonoBehaviour
{
    public float moveSpeed = 1f;
    public TMP_Text hintText;
    public TMP_Text catHintText;
    private Rigidbody2D _rigidbody;
    private Vector2 _position;
    private Corpse _corpse;
    private Cat _cat;

    void Start()
    {
        hintText.gameObject.SetActive(false);
        catHintText.gameObject.SetActive(false);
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

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (_corpse != null) 
            {
                _corpse.Clean();
                _corpse = null;
                hintText.gameObject.SetActive(false);
            }

            if (_cat != null) _cat.Pet();
        }
    }

    void FixedUpdate()
    {
        _rigidbody.linearVelocity = _position.normalized * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        Corpse corpse = collider.GetComponent<Corpse>();
        if (corpse != null)
        {
            _corpse = corpse;
            hintText.gameObject.SetActive(true);
        }

        Cat cat = collider.GetComponent<Cat>();
        if (cat != null)
        {
            _cat = cat;
            catHintText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        Corpse corpse = collider.GetComponent<Corpse>();
        if (corpse != null && _corpse == corpse)
        {
            _corpse = null;
            hintText.gameObject.SetActive(false);
        }

        Cat cat = collider.GetComponent<Cat>();
        if (cat != null && _cat == cat)
        {
            _cat = null;
            catHintText.gameObject.SetActive(false);
        }
    }
}