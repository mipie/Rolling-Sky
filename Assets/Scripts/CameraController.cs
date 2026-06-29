using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 _offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _offset = transform.position - player.transform.position;
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        transform.position = player.transform.position + _offset;
    }
}
