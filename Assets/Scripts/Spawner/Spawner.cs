using System.Collections;
using FMODUnity;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private float spawnCooldown = 2f;
    [SerializeField] private EventReference spawnSound;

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
                RuntimeManager.PlayOneShot(spawnSound, transform.position);
            }
            yield return wait;
        }
    }
}
