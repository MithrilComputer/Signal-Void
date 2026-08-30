using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float onTime = 0.5f;
    [SerializeField] private float offTime = 0.5f;

    private void Start()
    {
        StartCoroutine(Blink());
    }

    private System.Collections.IEnumerator Blink()
    {
        while (true)
        {
            targetLight.enabled = true;
            yield return new WaitForSeconds(onTime);

            targetLight.enabled = false;
            yield return new WaitForSeconds(offTime);
        }
    }
}