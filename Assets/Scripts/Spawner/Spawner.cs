using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private float spawnCooldown = 2f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnCooldown);

        while (true)
        {
            if (prefabToSpawn != null)
            {
                Instantiate(prefabToSpawn, transform.position, transform.rotation,  transform);
            }

            yield return wait;
        }
    }
}
