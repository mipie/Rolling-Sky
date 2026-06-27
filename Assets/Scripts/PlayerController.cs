using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor.UI;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rbPlayer;
    private bool isJumping;

    public GameOverScreen gameOverScreen;

    [Header("Movement Settings")]
    public float forwardSpeed = 10f;
    public float laneChangeSpeed = 15f;
    public float jumpForce = 5f;

    [Header("Track Boundary")]
    public float laneWidth = 1.0f;
    private int targetLane = 0;
    public int maxLaneLeft = -2;
    public int maxLaneRight = 2;

    
    void Start()
    {
        rbPlayer = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping)
        {
            rbPlayer.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            isJumping = true;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            if (targetLane > maxLaneLeft)
            {
                targetLane--;
            }
        }
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (targetLane < maxLaneRight)
            {
                targetLane++;
            }
        }

        float targetX = targetLane;
        float newZ = transform.position.z + forwardSpeed * Time.deltaTime;
        float newX = Mathf.Lerp(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, newZ);

    }

    void OnTriggerEnter(Collider other)
    {
        GameOver();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver();
        }

        if (collision.gameObject.name.Contains("Dale"))
        {
            isJumping = false;
        }
    }

    void GameOver()
    {
        gameOverScreen.Setup();
    }

}
