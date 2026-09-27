using SignalVoid.Model;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public PlayerSpawner playerSpawner;

    public static int targetSpawnPoint = 0;

    public bool IsInside { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        playerSpawner.SpawnPlayer(targetSpawnPoint);
    }

    public void LoadLevel(SceneDestination destination)
    {
        targetSpawnPoint = destination.SpawnPointID;

        IsInside = destination.IsInside;

        SceneManager.LoadScene(destination.Scene.ToString());
    }

    public void LoadMainLevel()
    {
        targetSpawnPoint = 0;

        IsInside = false;

        SceneManager.LoadScene("World");
    }
}
