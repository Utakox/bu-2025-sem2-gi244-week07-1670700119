using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;

    public Transform spawnPoint2;
    public GameObject obstaclePrefab;
    
    public GameObject obstaclePrefab2;
    public PlayerController player;

    void Start()
    {
        InvokeRepeating("Spawn", 0, 2.0f);
    }

    void Spawn()
    {

        if (player.isGameOver == false) 
        {
        Instantiate(
            obstaclePrefab,
            spawnPoint.position,
            obstaclePrefab.transform.rotation
        );

        Instantiate(obstaclePrefab2, spawnPoint2.position, obstaclePrefab2.transform.rotation);
        }
    }
}
