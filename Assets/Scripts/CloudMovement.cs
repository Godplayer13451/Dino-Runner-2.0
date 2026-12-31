
using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    // Start is called before the first frame update
   
    public float moveSpeed = 1.5f;
    public float minY = 2f;
    public float maxY = 4f;

    private Camera mainCamera;
    private SpriteRenderer cloudSprite;

    void Start()
    {
        mainCamera = Camera.main;
        cloudSprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (mainCamera == null) return;

        // Move cloud from right to left
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Get camera's left boundary
        float leftEdge = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0.5f, mainCamera.nearClipPlane)
        ).x;

        // Check if cloud has completely left the screen
        if (cloudSprite.bounds.max.x < leftEdge)
        {
            RespawnCloud();
        }
    }
    void RespawnCloud()
    {
        float rightEdge = mainCamera.ViewportToWorldPoint(
            new Vector3(1, 0.5f, mainCamera.nearClipPlane)
        ).x;
        float cloudWidth = cloudSprite.bounds.extents.x;
        float randomY = Random.Range(minY, maxY);
        transform.position = new Vector3(
            rightEdge + cloudWidth,
            randomY,
            transform.position.z
            );
    }
    }

    // Update is called once per frame

