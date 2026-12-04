using System.Runtime.CompilerServices;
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
   public AudioManagerSO audioManager;

   [SerializeField] private float testCurrentSpeed;
   [SerializeField] private Animator animator;    

   InputAction moveAction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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

        // Footsteps Sound
        if (Mathf.Abs(rb.linearVelocity.y) > 0.1f)
        {
            FootstepsSound();
        }
        else
        {
            playerData.footstepsTimer = 0;
        }

        // Detection for cars to decide when honking
        if (transform.position.y > 0)
        {
            // Player is above 0: activate left raycast
            gameManager.isHonking = Physics2D.Raycast(
                transform.position,
                Vector2.left,
                5f,
                LayerMask.GetMask("Vehicle")
            );
        }
        else if (transform.position.y < 0)
        {
            // Player is below 0: activate right raycast
            gameManager.isHonking = Physics2D.Raycast(
                transform.position,
                Vector2.right,
                5f,
                LayerMask.GetMask("Vehicle")
            );
        }
        else
        {
            gameManager.isHonking = false;
        }
        
        // Starting point, direction, distance, what layers the raycasts hit

        // Respawn and score
        if (transform.position.y > 11.10)
        {
            if (playerData.respawnTop == true)
            {
                gameManager.crossingCount++;
                audioManager.PlaySound(1);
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
                audioManager.PlaySound(1);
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
            audioManager.PlaySound(2);
            transform.position = playerData.currentRespawnPoint;
        }
    }
    private void FootstepsSound()
    {
        if (playerData.footstepsTimer > 0)
        {
            playerData.footstepsTimer -= Time.deltaTime;
        }
        else
        {
            audioManager.PlaySound(3);
            playerData.footstepsTimer = playerData.footstepsCooldown;
        }
    }
}
