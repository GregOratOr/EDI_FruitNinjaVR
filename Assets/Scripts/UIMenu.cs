using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class UIMenu : MonoBehaviour
{
	public AudioMixer audioMixer;
	// Start is called before the first frame update
	void Start()
    {
		audioMixer.SetFloat("Volume", 0f);
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
