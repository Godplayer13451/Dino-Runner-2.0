using UnityEngine;

[CreateAssetMenu(menuName = "Dino Runner/Course")]
public sealed class RunnerCourse : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private string recordId;
    [SerializeField] private Sprite backdrop;
    [SerializeField] private Sprite track;
    [SerializeField] private GameObject[] obstacles;
    [SerializeField, Min(0.1f)] private float startingSpeed = 5f;
    [SerializeField, Min(0.1f)] private float topSpeed = 8.6f;
    [SerializeField] private Vector2 spawnInterval = new Vector2(1.5f, 3f);

    public string DisplayName => displayName;
    public Sprite Backdrop => backdrop;
    public Sprite Track => track;
    public GameObject[] Obstacles => obstacles;
    public float StartingSpeed => startingSpeed;
    public float TopSpeed => topSpeed;
    public Vector2 SpawnInterval => spawnInterval;

    // Sunset Canyon keeps the record players earned when it was the sole course.
    public string BestScoreKey => string.IsNullOrEmpty(recordId)
        ? ScoreManager.BestScoreKey
        : $"{ScoreManager.BestScoreKey}.{recordId}";
}
