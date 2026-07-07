using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
	public GameObject scoreBoard;
	// Start is called before the first frame update
	private void Awake()
	{
		//scoreBoard.SetActive(false);
	}
	void Start()
    {
		
    }

    // Update is called once per frame
    void Update()
    {
        if(Timer.Is_Stopped == true)
		{
			//GameObject.Find("InGameMenu").GetComponent<Canvas>().enabled = true;
			//FindObjectOfType<CanvasRenderer>().SetAlpha(0);
			scoreBoard.SetActive(true);
			return;
		}
		else
		{
			//GameObject.Find("InGameMenu").GetComponent<Canvas>().enabled = false;
			scoreBoard.SetActive(false);
		}
    }
}
