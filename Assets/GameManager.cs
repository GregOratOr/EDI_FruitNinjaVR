using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    // Start is called before the first frame update
    void Start()
    {
        
    }

	public void Restart()
	{
		//FindObjectOfType<PlayerUI>().scoreBoard.SetActive(false);
		Time.timeScale = 1;
		SceneManager.LoadScene(1);
	}

	public void Exit()
	{
		SceneManager.LoadScene(0);
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
