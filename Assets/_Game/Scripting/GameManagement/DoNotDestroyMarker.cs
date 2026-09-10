using UnityEngine;

public class DoNotDestroyMarker : MonoBehaviour
{
    static DoNotDestroyMarker instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }
}
