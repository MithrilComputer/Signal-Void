using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public void OnExitPressed()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        
        #else
            Application.Quit();
        
        #endif
    }
}
