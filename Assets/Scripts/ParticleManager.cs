using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    public ParticleSystem particleEffect;

    // Start is called before the first frame update
    void Start()
    {
        if (particleEffect != null && !particleEffect.isPlaying)
        {
            particleEffect.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
