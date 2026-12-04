using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameManagerSO gameManager;
    public PlayerSO playerData;
    public AudioManagerSO audioManager;
    public ButtonManager buttonManager;

    public Camera cam = Camera.main;

    public float hornCooldown = 2f;
    private float hornTimer = 0f;
    public bool hasPlayedCountdown;

    public GameObject mainMenu;
    public GameObject timerGameObject;
    public GameObject scoreGameObject;
    public GameObject pauseButton;
    public GameObject gameOver;
    public GameObject player;

    public GameObject Group1;
    public GameObject Group2;
    public GameObject Group3;
    public GameObject Group4;
    public GameObject Group5;
    public GameObject Group6;

    private float timerAmount;
    [SerializeField] private TextMeshProUGUI timer;
    [SerializeField] private float scoreAmount;
    [SerializeField] private TextMeshProUGUI score;

    void Awake()
    {
        CameraMainMenu(); // Everytime the game starts, ensures that the camera is centered on the main Menu
    }
    void Start()
    {
        //audioManager.PlaySound(0);
    }

    void Update()
    {
        /*
        if (gameManager.isInMenu == true)
        {
            CameraMainMenu();
            cam.transform.position = new Vector3(0, 0, -10);
        }
        if (gameManager.isInMenu == false)
        {
            CameraGameplay();
        }
        */

        // Timer
        if (gameManager.isInMenu == false)
        {
            timerGameObject.SetActive(true);
            scoreGameObject.SetActive(true);
            pauseButton.SetActive(true); 
            timerAmount = timerAmount - Time.deltaTime;
            timer.text = "Time Left: " + Mathf.CeilToInt(timerAmount);
            score.text = "Score: " + (gameManager.crossingCount);
        }
        if (gameManager.isInMenu == true)
        {
            scoreGameObject.SetActive(false);
            timerGameObject.SetActive(false);
            pauseButton.SetActive(false);
            timerAmount = 180;
        }

        if (timerAmount < 0)
        {
            buttonManager.GameOver();
        }

        if (timerAmount <= 10 && hasPlayedCountdown == false)
        {
            audioManager.PlaySound(13);
            hasPlayedCountdown = true;
        }

        // Horn
        if (hornTimer > 0)
        {
            hornTimer -= Time.deltaTime;
        }

        if (gameManager.isHonking && hornTimer <= 0)
        {
            int randomNumber = Random.Range(1, 3);
            if (randomNumber == 1)
            {
                audioManager.PlaySound(4);
            }
            if (randomNumber == 2)
            {
                audioManager.PlaySound(8);
            }
            hornTimer = hornCooldown;
        }

        // Music
        if (gameManager.menuMusic == true)
        {
            audioManager.PlaySound(15);
            gameManager.menuMusic = false;
        }

        if (gameManager.gameMusic == true)
        {
            audioManager.PlaySound(0);
            gameManager.gameMusic = false;
        }

    }
    public void CameraMainMenu()
    {
        gameManager.isInMenu = true;
        player.transform.position = new Vector3(0, -12, 0);
        cam.transform.position = new Vector3(0, 0, -10);
        cam.transform.position = new Vector3(0, 0, -10);
        playerData.respawnTop = true;
        hasPlayedCountdown = false;
        gameManager.menuMusic = true;
        gameManager.gameMusic = false;
        mainMenu.SetActive(true);
        Group1.SetActive(true);
        Group2.SetActive(false);
        Group3.SetActive(false);
        Group4.SetActive(false);
        Group5.SetActive(false);
        Group6.SetActive(false);
    }
    public void CameraGameplay()
    {
        gameManager.isInMenu = false;
        gameManager.crossingCount = 0;
        gameManager.menuMusic = false;
        gameManager.gameMusic = true;
    }
}
