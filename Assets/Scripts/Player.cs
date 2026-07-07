using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
	public static int healthVal = 100;
	public static int scoreVal = 0;
	public int timer = 200;
	public TextMeshProUGUI scoreValTxt;
	public TextMeshProUGUI scoreValTxt1;
	public TextMeshProUGUI healthValTxt;
	
    // Start is called before the first frame update
    void Start()
    {
		scoreValTxt.text = scoreVal.ToString();
		scoreValTxt1.text = scoreVal.ToString();
		healthValTxt.text = healthVal.ToString();
    }

	// Update is called once per frame
	void Update()
	{
		scoreValTxt.text = scoreVal.ToString();
		scoreValTxt1.text = scoreVal.ToString();
		//healthValTxt.text = healthVal.ToString();
		/*
			if (healthVal == 0)
			{
				Debug.Log("GAME OVER!!!!");
				UnityEditor.EditorApplication.isPlaying = false;
			}
		*/
	}
}
