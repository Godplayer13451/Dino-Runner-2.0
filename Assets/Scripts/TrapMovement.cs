using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TrapMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D body;
    private Collider2D trapCollider;
    private Collider2D runnerCollider;
    private Camera runCamera;
    private bool cleared;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        trapCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        runCamera = Camera.main;
    }

    public void TrackRunner(Collider2D runner)
    {
        runnerCollider = runner;
    }

    private void FixedUpdate()
    {
        GameManager game = GameManager.instance;
        if (game == null || !game.gameStarted)
            return;

        if (!cleared && trapCollider != null && runnerCollider != null &&
            trapCollider.bounds.max.x < runnerCollider.bounds.min.x)
        {
            cleared = true;
            game.RecordTrapClear();
        }

        float despawnX = runCamera != null
            ? runCamera.ViewportToWorldPoint(Vector3.zero).x - 2f
            : -15f;
        if (body.position.x < despawnX)
        {
            Destroy(gameObject);
            return;
        }

        body.MovePosition(body.position + Vector2.left * (moveSpeed * game.SpeedMultiplier * Time.fixedDeltaTime));
    }
}
