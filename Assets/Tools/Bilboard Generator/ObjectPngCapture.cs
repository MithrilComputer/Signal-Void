using UnityEngine;
using System.IO;

public class ObjectPngCapture : MonoBehaviour
{
    public Camera captureCamera;
    public RenderTexture renderTexture;

    [ContextMenu("Capture PNG")]
    public void Capture()
    {
        RenderTexture previous = RenderTexture.active;

        captureCamera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;

        captureCamera.Render();

        Texture2D image = new Texture2D(
            renderTexture.width,
            renderTexture.height,
            TextureFormat.RGBA32,
            false
        );

        image.ReadPixels(
            new Rect(0, 0, renderTexture.width, renderTexture.height),
            0,
            0
        );

        image.Apply();

        byte[] png = image.EncodeToPNG();

        string path = Path.Combine(
            Application.dataPath,
            "Object.png"
        );

        File.WriteAllBytes(path, png);

        captureCamera.targetTexture = null;
        RenderTexture.active = previous;

        DestroyImmediate(image);

        Debug.Log("Saved PNG to: " + path);
    }
}