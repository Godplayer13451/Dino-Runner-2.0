using TMPro;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CanyonScenery : MonoBehaviour
{
    [SerializeField] private SpriteRenderer backdrop;
    [SerializeField] private SpriteRenderer track;
    [SerializeField] private Collider2D ground;
    [SerializeField] private TMP_Text courseNameText;

    private Camera worldCamera;
    private float distance;

    private void Awake()
    {
        worldCamera = GetComponent<Camera>();
    }

    private void Start()
    {
        RunnerCourse course = GameManager.instance != null ? GameManager.instance.Course : null;
        if (course == null)
            return;

        if (backdrop != null && course.Backdrop != null)
            backdrop.sprite = course.Backdrop;
        if (track != null && course.Track != null)
            track.sprite = course.Track;
        if (courseNameText != null)
            courseNameText.SetText(course.DisplayName);
    }

    private void LateUpdate()
    {
        GameManager game = GameManager.instance;
        if (game != null && game.gameStarted)
            distance += game.RunSpeed * Time.deltaTime;

        float height = worldCamera.orthographicSize * 2f;
        float width = height * worldCamera.aspect;
        Vector3 center = worldCamera.transform.position;

        if (backdrop != null && backdrop.sprite != null)
            FitBackdrop(center, width, height);
        if (track != null && track.sprite != null && ground != null)
            FitTrack(center.x, width);
    }

    private void FitBackdrop(Vector3 center, float width, float height)
    {
        Vector2 artSize = backdrop.sprite.bounds.size;
        float scale = Mathf.Max(width / artSize.x, height / artSize.y) * 1.035f;
        float drift = Mathf.Min(0.55f, (artSize.x * scale - width) * 0.45f);

        // Slow, bounded pan keeps a single panorama seamless at any aspect ratio.
        backdrop.transform.localScale = new Vector3(scale, scale, 1f);
        backdrop.transform.position = new Vector3(center.x - Mathf.Sin(distance * 0.02f) * drift,
            center.y, backdrop.transform.position.z);
    }

    private void FitTrack(float centerX, float width)
    {
        Vector2 tile = track.sprite.bounds.size;
        float trackWidth = Mathf.Ceil(width / tile.x + 3f) * tile.x;
        track.size = new Vector2(trackWidth, tile.y);

        // Move by complete tile widths so the wrap never jumps on screen.
        track.transform.position = new Vector3(centerX - Mathf.Repeat(distance, tile.x),
            ground.bounds.max.y - tile.y * 0.5f, track.transform.position.z);
    }
}
