using UnityEditor;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 5f;       // Units per second

    [SerializeField] private Rigidbody2D rb;               // Rigidbody2D on Player

    [SerializeField] private SpriteRenderer spriteRenderer; // SpriteRenderer on SpriteHolder

    [SerializeField] private Animator playerAnimator; // Animation component on Player



    private void Start()
    {
        BeastTeam playerTeam = GetComponent<BeastTeam>();
        BeastTeamManager.Instance.RegisterPlayerTeam(playerTeam);
    }

    void FixedUpdate()
    {
        Vector2 movement = Vector2.zero;

        // --- Movement Input ---
        if (Input.GetKey(KeyCode.D))
        {
            movement += Vector2.right;
        }
        if (Input.GetKey(KeyCode.A))
        {
            movement += Vector2.left;
        }
        if (Input.GetKey(KeyCode.W))
        {
            movement += Vector2.up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            movement += Vector2.down;
        }
        if (Input.GetKey(KeyCode.E))
        {
            playerAnimator.SetTrigger("attack1");
        }
        if (Input.GetKey(KeyCode.Space))
        {
            playerAnimator.SetTrigger("jump");
        }

        bool isMoving = movement != Vector2.zero;

        if (isMoving)
        {
            if (movement.magnitude > 1f)
            {
                movement.Normalize();
            }
            // Move the player
            rb.linearVelocity = movement * playerSpeed;

            // Rotate to face movement direction
            //float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg;
            //rb.MoveRotation(angle);

            // Flip sprite when moving left
            spriteRenderer.flipX = movement.x < 0;
        }
        else
        {
            // Stop the player if not moving
            rb.linearVelocity = Vector2.zero;
        }
        // Set animation states based on movement
        playerAnimator.SetBool("isRunning", isMoving);
       
    }
}
