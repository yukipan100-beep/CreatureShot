using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [Header("¶¬€–Ú")]
    [SerializeField] GameObject[] carPrefabs;
    [SerializeField] float minSpawnTime = 2;
    [SerializeField] float maxSpawnTime = 4;

    float spawnTime;

    GameObject carObj;

    void Start()
    {
        
    }

    void Update()
    {
        float randomSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);

        spawnTime += Time.deltaTime;

        if(spawnTime > maxSpawnTime )
        {
            spawnTime = 0;
            Spawn();
        }
    }

    void Spawn() //ƒ‰ƒ“ƒ_ƒ€‚ÈÔ‚ğ¶¬
    {
        int randomCar = Random.Range(0, carPrefabs.Length);
        Quaternion rotation = Quaternion.Euler(0, 90, 0);

        carObj = Instantiate(carPrefabs[randomCar], transform.position, rotation);
    }
}
