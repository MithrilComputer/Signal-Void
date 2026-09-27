using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject playerPrefab;

    [SerializeField]
    private GameObject playerHudPrefab;

    public static GameObject PlayerInstance { get; private set; }

    public GameObject SpawnPlayer(int spawnPointID)
    {
        SpawnPoint[] spawnPoints = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);

        foreach (SpawnPoint spawnPoint in spawnPoints)
        {
            if (spawnPoint.spawnPointID == spawnPointID)
            {
                Instantiate(playerHudPrefab, Vector3.zero, Quaternion.identity);

                GameObject player = Instantiate(playerPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);

                PlayerInstance = player;

                return player;
            }
        }

        Debug.LogError($"Spawn point with ID {spawnPointID} not found.");
        return null;
    }
}
