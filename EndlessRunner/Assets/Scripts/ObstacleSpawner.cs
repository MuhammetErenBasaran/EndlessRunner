using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public Transform player;
    public float spawnDistance = 60f;
    public float minInterval = 2f;
    public float maxInterval = 4f;

    private float timer = 0f;
    private float nextSpawn = 5f;

    private Vector3[] lanePositions = new Vector3[]
{
    new Vector3(-2.5f, 1.6f, 0f),
    new Vector3(0f,    1.6f, 0f),
    new Vector3(2.5f,  1.6f, 0f)
};
    void Update()
{
    if (player == null) return;
    if (!player.GetComponent<PlayerController>().isAlive) return;
    
    // Z 120'den sonra engel çıkmasın
    if (player.position.z > 100f) return;

    timer += Time.deltaTime;

    if (timer >= nextSpawn)
    {
        timer = 0f;
        nextSpawn = Random.Range(minInterval, maxInterval);
        SpawnObstacle();
    }
}

    void SpawnObstacle()
{
    if (obstaclePrefabs.Length == 0) return;

    int lane = Random.Range(0, 3);
    int prefabIndex = Random.Range(0, obstaclePrefabs.Length);

    Vector3 spawnPos = lanePositions[lane];
    spawnPos.z = player.position.z + spawnDistance;

    GameObject obj = Instantiate(obstaclePrefabs[prefabIndex], spawnPos, Quaternion.identity);
    Destroy(obj, 10f);

    // Obstacle spawn olduğunda değil, geçildiğinde puan ver
    StartCoroutine(GivePuanWhenPassed(obj));
}

System.Collections.IEnumerator GivePuanWhenPassed(GameObject obstacle)
{
    while (obstacle != null)
    {
        // Obstacle player'ın gerisine geçtiyse puan ver
        if (obstacle.transform.position.z < player.position.z - 2f)
        {
            GameManager.instance.AddScore(5);
            yield break;
        }
        yield return null;
    }
}
}