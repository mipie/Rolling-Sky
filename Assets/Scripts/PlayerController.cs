using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [Header("Movement Settings")]
    public float forwardSpeed = 10f;
    public float laneChangeSpeed = 15f;

    [Header("Track Boundary")]
    public float laneWidth = 1.0f;
    private int targetLane = 0;
    public int maxLaneLeft = -2;
    public int maxLaneRight = 2;

    
    void Start()
    {

    }

    void Update()
    {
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

        float targetX = targetLane * laneWidth;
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
    }

    void GameOver()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

}
