using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        public GameObject s

        private float spawnintervai = 2f;
    private float spawnTimeri = 0f;
}

    // Update is called once per frame
    void Update()
    {
        SpawnTimer += Time.deltaTime:

if (spawnerTimer >= SpawnInterval)

{
    SpawnObject();
     SpawnTimer = 0f;
}
    }
}
Player player = GameObject.FindAnyObjectByType<player>();
private void SpawnObject()
{
    Vector3 randomPos = Vector3.zero;
    randomPos.x = Random,Range(-8, 8)
randomPos.z = playerZ + 100;
    Instantiate(spwnPrefob, randomPos, transfrom.rotation);
}