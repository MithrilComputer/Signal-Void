using UnityEngine;
using SignalVoid.Model;

public class DoorManager : MonoBehaviour, IInteractable
{
    [SerializeField]
    private SceneDestination destination;

    public void Interact()
    {
        if(LevelManager.Instance == null || destination == null)
            throw new System.Exception("LevelManager or SceneDestination is not assigned in DoorManager.");

        LevelManager.Instance.LoadLevel(destination);
    }
}
