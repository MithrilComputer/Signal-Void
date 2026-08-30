using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class Billboard : MonoBehaviour
{
    private Camera GetCamera()
    {
        if (Application.isPlaying)
        {
            return Camera.main;
        }

#if UNITY_EDITOR
        if (SceneView.lastActiveSceneView != null)
        {
            return SceneView.lastActiveSceneView.camera;
        }
#endif

        return null;
    }

    private void LateUpdate()
    {
        Camera targetCamera = GetCamera();

        if (targetCamera == null)
            return;

        Vector3 direction =
            targetCamera.transform.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(-direction);
    }
}