using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Input dari keyboard
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D atau ← →
        movement.y = Input.GetAxisRaw("Vertical");   // W/S atau ↑ ↓
    }

    void FixedUpdate()
    {
        // Menggerakkan player
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}