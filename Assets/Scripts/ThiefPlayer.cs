using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class ThiefPlayer : MonoBehaviour
{
    public float speed = 10f;
    public float startTime = 75f;
    public TextMeshProUGUI gemText;
    public TextMeshProUGUI timerText;
    public GameObject endPanel;
    public TextMeshProUGUI endTitle;
    public ExitDoor exitDoor;
    public GuardAI guard;

    private Rigidbody rb;
    private Vector2 move;
    private int gems;
    private int totalGems;
    private float timeLeft;
    private bool gameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // A sleeping body would not notice the guard walking into it.
        rb.sleepThreshold = 0f;
        totalGems = GameObject.FindGameObjectsWithTag("PickUp").Length;
        timeLeft = startTime;
        endPanel.SetActive(false);
        UpdateTexts();
    }

    void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    void Update()
    {
        if (gameOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Restart();
            }
            return;
        }

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        UpdateTexts();

        if (timeLeft <= 0f)
        {
            EndGame("BOOM!");
        }
    }

    void FixedUpdate()
    {
        if (!gameOver)
        {
            rb.AddForce(new Vector3(move.x, 0f, move.y) * speed);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameOver) return;

        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            gems++;
            UpdateTexts();

            if (gems >= totalGems)
            {
                exitDoor.Open();
            }
        }
        else if (exitDoor.IsOpen && other.gameObject == exitDoor.gameObject)
        {
            EndGame("LOLOS!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!gameOver && collision.gameObject.CompareTag("Enemy"))
        {
            EndGame("TERTANGKAP!");
        }
    }

    void UpdateTexts()
    {
        gemText.text = gems + "/" + totalGems;
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    void EndGame(string message)
    {
        gameOver = true;
        rb.isKinematic = true;
        guard.Stop();
        endTitle.text = message;
        endPanel.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
