using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fruit : MonoBehaviour
{
	public int fruitVal = 10;
	public GameObject part;
	public int damage = 10;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "Ground")
		{
			Player.healthVal -= damage;
			Destroy(gameObject);
		}
	}
/*
	// Start is called before the first frame update
	void Start()
    {
		
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	*/
}
