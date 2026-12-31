using UnityEngine;

public class TrapSpawner : MonoBehaviour
{
    [SerializeField] private Collider2D ground;
    [SerializeField] private Collider2D runner;
    [SerializeField, Min(0f)] private float firstSpawnTime = 0.75f;

    private Camera runCamera;
    private RunnerCourse course;
    private float spawnTimer;

    private void Start()
    {
        runCamera = Camera.main;
        course = GameManager.instance != null ? GameManager.instance.Course : null;
        spawnTimer = firstSpawnTime;
    }

    private void Update()
    {
        if (course == null || GameManager.instance == null || !GameManager.instance.gameStarted)
            return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f)
            return;

        SpawnTrap();
        float minimum = Mathf.Max(0.1f, course.SpawnInterval.x);
        spawnTimer = Random.Range(minimum, Mathf.Max(minimum, course.SpawnInterval.y));
    }

    private void SpawnTrap()
    {
        GameObject[] obstacles = course.Obstacles;
        if (obstacles == null || obstacles.Length == 0)
            return;

        GameObject prefab = obstacles[Random.Range(0, obstacles.Length)];
        if (prefab == null)
            return;

        Vector3 spawnPosition = transform.position;
        if (runCamera != null)
            spawnPosition.x = runCamera.ViewportToWorldPoint(Vector3.right).x + 1.85f;

        // The first physics pose already rests on the track, so interpolation never
        // draws the trap between the spawn point and a corrected position.
        bool placedOnTrack = false;
        if (ground != null && prefab.TryGetComponent(out PolygonCollider2D shape) && shape.pathCount > 0)
        {
            float lowestPoint = GetLowestPoint(shape);
            if (!float.IsPositiveInfinity(lowestPoint))
            {
                spawnPosition.y = ground.bounds.max.y - lowestPoint;
                placedOnTrack = true;
            }
        }

        GameObject trap = Instantiate(prefab, spawnPosition, Quaternion.identity);
        if (!placedOnTrack && ground != null && trap.TryGetComponent(out Collider2D collider) &&
            trap.TryGetComponent(out Rigidbody2D body))
        {
            spawnPosition.y += ground.bounds.max.y - collider.bounds.min.y;
            body.position = spawnPosition;
        }

        if (trap.TryGetComponent(out TrapMovement movement))
            movement.TrackRunner(runner);
    }

    private static float GetLowestPoint(PolygonCollider2D shape)
    {
        float lowestPoint = float.PositiveInfinity;
        float scaleY = shape.transform.localScale.y;
        for (int path = 0; path < shape.pathCount; path++)
        {
            foreach (Vector2 point in shape.GetPath(path))
                lowestPoint = Mathf.Min(lowestPoint, (point.y + shape.offset.y) * scaleY);
        }

        return lowestPoint;
    }
}
