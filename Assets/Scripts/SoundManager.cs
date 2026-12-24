using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource soundEffect;

    // Start is called before the first frame update
    void Start()
    {
        if (soundEffect != null && !soundEffect.isPlaying)
        {
            soundEffect.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
