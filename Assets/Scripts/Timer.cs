using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
	public TextMeshProUGUI timerValTxt;
	public int clock = 100;
	public static bool Is_Stopped = false;
	// Start is called before the first frame update
	private void Awake()
	{
		timerValTxt.text = clock.ToString();
	}
	void Start()
    {
		FindObjectOfType<PlayerUI>().scoreBoard.SetActive(false);
		Debug.Log(FindObjectOfType<PlayerUI>().scoreBoard.activeSelf);
		timerValTxt = gameObject.GetComponent<TextMeshProUGUI>();
		InvokeRepeating("ReduceTime", 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	void ReduceTime()
	{
		if(timerValTxt.text == "1")
		{
			Is_Stopped = true;
			Time.timeScale = 0;
			//UnityEditor.EditorApplication.isPlaying = false;
		}
		clock--;
		timerValTxt.text = clock.ToString();
	}
}
