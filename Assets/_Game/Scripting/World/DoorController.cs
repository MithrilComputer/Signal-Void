using UnityEngine;
using SignalVoid.Model;

public class DoorManager : MonoBehaviour, IInteractable
{
    [SerializeField]
    private SceneDestination destination;

    private AudioSource source;

    private void Start()
    {
        source = gameObject.GetComponent<AudioSource>();
    }

    public void Interact()
    {
        if(source != null)
            source.Play();

        if(LevelManager.Instance == null || destination == null)
            throw new System.Exception("LevelManager or SceneDestination is not assigned in DoorManager.");

        LevelManager.Instance.LoadLevel(destination);
    }
}
