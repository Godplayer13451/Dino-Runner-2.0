using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class DinoController : MonoBehaviour
{
    private const float JumpBuffer = 0.12f;
    private const float PointerDelay = 0.2f;
    private const float RunnerViewportX = 0.16f;
    private const float RunFramesPerSecond = 15f;

    [SerializeField] private float jumpForce = 9.2f;
    [SerializeField] private SpriteRenderer dinoVisual;
    [SerializeField] private DinoAppearance spinosaurus;
    [SerializeField] private DinoAppearance deinonychus;

    private Rigidbody2D body;
    private Camera runCamera;
    private DinoAppearance appearance;
    private float pointerUnlockTime;
    private float jumpRequestExpires = float.NegativeInfinity;
    private float runFrame;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        if (dinoVisual == null)
            dinoVisual = GetComponentInChildren<SpriteRenderer>();

        appearance = DinoSelection.SelectedIndex == DinoSelection.Deinonychus ? deinonychus : spinosaurus;
        if (dinoVisual != null && appearance != null)
            dinoVisual.sprite = appearance.RunFrame(0);
    }

    private void Start()
    {
        runCamera = Camera.main;
        PositionOnTrack();
        pointerUnlockTime = Time.unscaledTime + PointerDelay;
    }

    private void Update()
    {
        if (GameManager.instance == null || !GameManager.instance.gameStarted)
            return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || PointerPressed())
            TryJump();

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (GameManager.instance == null || !GameManager.instance.gameStarted)
            return;

        PositionOnTrack();

        if (IsGrounded && Time.time <= jumpRequestExpires)
        {
            IsGrounded = false;
            jumpRequestExpires = float.NegativeInfinity;
            body.velocity = new Vector2(0f, jumpForce);
        }
    }

    public void TryJump()
    {
        if (GameManager.instance != null && GameManager.instance.gameStarted)
            jumpRequestExpires = Time.time + JumpBuffer;
    }

    private bool PointerPressed()
    {
        if (Time.unscaledTime < pointerUnlockTime)
            return false;

        if (Input.touchCount == 0)
            return Input.GetMouseButtonDown(0);

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).phase == TouchPhase.Began)
                return true;
        }

        return false;
    }

    private void PositionOnTrack()
    {
        if (runCamera == null)
            return;

        float trackX = runCamera.ViewportToWorldPoint(new Vector3(RunnerViewportX, 0.5f)).x;
        if (!Mathf.Approximately(body.position.x, trackX))
            body.position = new Vector2(trackX, body.position.y);
    }

    private void UpdateAnimation()
    {
        if (dinoVisual == null || appearance == null)
            return;

        if (!IsGrounded)
        {
            dinoVisual.sprite = appearance.Jump;
            return;
        }

        runFrame = Mathf.Repeat(runFrame + RunFramesPerSecond * Time.deltaTime, appearance.RunFrameCount);
        dinoVisual.sprite = appearance.RunFrame((int)runFrame);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            IsGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            IsGrounded = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameManager game = GameManager.instance;
        if (game == null || !game.gameStarted || !other.TryGetComponent<TrapMovement>(out _))
            return;

        if (dinoVisual != null && appearance != null)
            dinoVisual.sprite = appearance.Defeat;

        game.GameOver();
    }
}
