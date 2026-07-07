using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonSelectorScript : MonoBehaviour
{
	public List<GameObject> cannonList = new List<GameObject>();
	//GameObject muzzle;
	static int n;
	// Start is called before the first frame update
	void Start()
    {
		StartCoroutine("SpawnTime");
		//muzzle = cannonList[0].transform.GetChild(0).gameObject;
	}

	IEnumerator SpawnTime()
	{
		while(true)
		{
			yield return new WaitForSeconds(0.1f);
			Select();
			yield return new WaitForSeconds(2f);
		}
		
		//Select();
	}
	/*
	public GameObject get_muzzle()
	{
		muzzle = cannonList[Random.Range(0, cannonList.Count)].transform.GetChild(0).gameObject;
		return (muzzle);
	}
	*/

	public void Select()
	{
		n = Random.Range(0, cannonList.Count);
		foreach(GameObject child in cannonList) 
		{
			child.transform.GetChild(0).gameObject.SetActive(false);
		}
		cannonList[n].transform.GetChild(0).gameObject.SetActive(true);
		//n = 0;
	}

	
    // Update is called once per frame
    void Update()
    {
		//Select();
		//Debug.Log(muzzle.name);
    }
}
