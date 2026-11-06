using System.Collections.Generic;
using UnityEngine;

public class RandomSoundManager : MonoBehaviour
{
    [SerializeField]
    private List<AudioClip> clips;
    
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private Transform audioTransform;

    [SerializeField]
    private float radiusOuter = 24f;
    
    [SerializeField]
    private float radiusInner = 15f;

    [SerializeField]
    private float soundHeight = 10f;

    [SerializeField]
    private float minTime = 40f;

    [SerializeField]
    private float maxTime = 120f;

    private int lastSoundIndex = -1;

    private float timeKeep = 0f;

    private float pickedTime = 0f;

    private Vector3 worldSpaceAudioPos = Vector3.zero;

    void Start()
    {
        pickedTime = Random.Range(minTime, maxTime);
    }

    // Update is called once per frame
    void Update()
    {
        timeKeep += Time.deltaTime;

        SetAudioPos();

        if (timeKeep >= pickedTime)
        {
            Vector2 randomPos = Random.insideUnitCircle.normalized * Random.Range(radiusInner, radiusOuter);

            worldSpaceAudioPos = transform.position + new Vector3(randomPos.x, soundHeight, randomPos.y);

            PlayRandomSound();
            timeKeep = 0f;
            pickedTime = Random.Range(minTime, maxTime);
        }
    }

    private void SetAudioPos()
    {
        audioTransform.position = worldSpaceAudioPos;
    }

    private void PlayRandomSound()
    {
        if (clips.Count == 0)
            return;

        int randomIndex = Random.Range(0, clips.Count);

        if (clips.Count > 1)
        {
            while (randomIndex == lastSoundIndex)
            {
                randomIndex = Random.Range(0, clips.Count);
            }
        }

        lastSoundIndex = randomIndex;

        audioSource.clip = clips[randomIndex];

        audioSource.Play();
    }
}
