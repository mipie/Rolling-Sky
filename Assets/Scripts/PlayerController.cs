using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rbPlayer;
    private bool _isJumping;
    private int _count;

    public GameOverScreen gameOverScreen;
    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;
    

    [Header("Movement Settings")]
    public float forwardSpeed = 5f;
    public float maxSpeed = 25f;
    public float laneChangeSpeed = 15f;
    public float jumpForce = 5f;

    [Header("Track Boundary")]
    private int _targetLane = 0;
    public int maxLaneLeft = -2;
    public int maxLaneRight = 2;

    
    private void Start()
    {
        _rbPlayer = GetComponent<Rigidbody>();
        _count = 0;
        setCountText();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !_isJumping)
        {
            _rbPlayer.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            _isJumping = true;
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            if (_targetLane > maxLaneLeft)
            {
                _targetLane--;
            }
        }
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (_targetLane < maxLaneRight)
            {
                _targetLane++;
            }
        }

        float targetX = _targetLane;
        var newZ = transform.position.z + forwardSpeed * Time.deltaTime;
        var newX = Mathf.Lerp(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = new Vector3(newX, transform.position.y, newZ);

    }
    
    private void setCountText()
    {
        countText.text = "Count: " + _count.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Obstacle") || other.gameObject.CompareTag("Hole"))
        {
            GameOver();
        }

        if (other.gameObject.CompareTag("PickUp"))
        {
            _count++;
            setCountText();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver();
        }

        if (collision.gameObject.name.Contains("Dale"))
        {
            _isJumping = false;
        }
    }

    public void IncreaseSpeed(float amount)
    {
        if (forwardSpeed < maxSpeed)
        {
            forwardSpeed += amount;
        }
    }

    private void GameOver()
    {
        
        gameOverScreen.Setup(_count);
    }

}
