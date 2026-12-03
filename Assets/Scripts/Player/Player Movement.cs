using Unity.VisualScripting;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
   public Vector2 speed;
   public Rigidbody2D rb;

   public PlayerSO playerData;
   public GameManagerSO gameManager;

   [SerializeField] private float testCurrentSpeed;
   [SerializeField] private Animator animator;    

   InputAction moveAction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //audioManager.PlayMusic();
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Update()
    {
        // Movement here
        float verticalInput = 0f;
        if (gameManager.isInMenu == false)
        {
            if (Touchscreen.current != null)
            {
                foreach (var touch in Touchscreen.current.touches)
                {
                    if (touch.press.isPressed)
                    {
                        float touchX = touch.position.ReadValue().x;

                        if (touchX < Screen.width / 2f)
                        {
                            verticalInput = 1f;
                        }
                        else
                        {
                            verticalInput = -1f;
                        }

                        break;
                    }
                }
            }
        }
        rb.linearVelocity = new Vector2(0, verticalInput * speed.y);
        testCurrentSpeed = rb.linearVelocity.magnitude;
        playerData.playerPosition = rb.position;

        // Animations
        if (rb.linearVelocity.y > 0)
        {
            animator.SetBool("isWalkingForward", true);
            animator.SetBool("isWalkingBackwards", false);
            animator.SetBool("isIdle", false);
        }
        if (rb.linearVelocity.y < 0)
        {
            animator.SetBool("isWalkingBackwards", true);
            animator.SetBool("isWalkingForward", false);
            animator.SetBool("isIdle", false);
        }
        if (rb.linearVelocity.y < 1 && rb.linearVelocity.y > -1)
        {
            animator.SetBool("isIdle", true);
            animator.SetBool("isWalkingBackwards", false);
            animator.SetBool("isWalkingForward", false);
        }


        // Detection for cars to decide when honking
        gameManager.isHonking =
            Physics2D.Raycast(transform.position, Vector2.left, 5f, LayerMask.GetMask("Vehicle")) ||
            Physics2D.Raycast(transform.position, Vector2.right, 5f, LayerMask.GetMask("Vehicle")); // Starting point, direction, distance, what layers the raycasts hit
           // Raycast might hit vehicle moving away, could add invisible 2d sprite which blocks the cast

        // Respawn and score
        if (transform.position.y > 11.10)
        {
            if (playerData.respawnTop == true)
            {
                gameManager.crossingCount++;
                playerData.respawnTop = false;
                playerData.respawnBottom = true;
            }
            playerData.currentRespawnPoint = playerData.topRespawnLocation;
        }
        if (transform.position.y < -10.58)
        {
            if (playerData.respawnBottom == true)
            {
                gameManager.crossingCount++;
                playerData.respawnTop = true;
                playerData.respawnBottom = false;
            }
            playerData.currentRespawnPoint = playerData.bottomRespawnLocation;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Vehicle"))
        {
            transform.position = playerData.currentRespawnPoint;
        }
    }
}
