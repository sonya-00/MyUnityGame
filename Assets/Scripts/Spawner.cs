using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject bonusPrefab;   // сделаем дальше
    public float spawnInterval = 2f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0;
            float randX = Random.Range(8f, 12f);
            Vector3 pos = new Vector3(randX, -2.5f, 0);
            Instantiate(obstaclePrefab, pos, Quaternion.identity);

            // 30% шанс бонуса
            if (Random.value < 0.3f && bonusPrefab != null)
                Instantiate(bonusPrefab, pos + Vector3.up, Quaternion.identity);
        }
    }
}
