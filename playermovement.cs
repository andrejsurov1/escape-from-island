using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    public float speed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        Vector2 direction = new Vector2(0, 0);

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.wKey.isPressed) direction.y += 1f;
        if (keyboard.sKey.isPressed) direction.y -= 1f;
        if (keyboard.aKey.isPressed) direction.x -= 1f;
        if (keyboard.dKey.isPressed) direction.x += 1f;

        if (direction.magnitude > 1) direction.Normalize();

        rb.MovePosition(rb.position + direction * (speed * Time.fixedDeltaTime));

        if (direction.x > 0) sr.flipX = false;
        else if (direction.x < 0) sr.flipX = true;
        if (direction.y > 0) sr.flipY = true;
        else if (direction.y < 0) sr.flipY = false;
    }
}