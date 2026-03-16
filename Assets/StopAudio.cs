using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopAudio : MonoBehaviour
{
    public AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GlobalDataManager.isStop)
        {
            audioSource.Pause();
            return;
        }
        if(!GlobalDataManager.isStop && audioSource.isPlaying)
        {
            return;
        }
        audioSource.UnPause();
    }
}
