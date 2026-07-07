using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SwordFruitCollision : MonoBehaviour
{
	public float spread = 0.5f;
	public float divFactor = 1000;
	public List<GameObject> Safe = new List<GameObject>();
	public AudioSource fruit_slice;
	GameObject parts;
	private void OnTriggerEnter(Collider other)
	{
		
		//parts = other.GetComponent<fruit>().part;
		if (!Safe.Contains(other.gameObject))
		{
			parts = other.gameObject.GetComponent<fruit>().part;
			Debug.Log("Hit!!!!!!");
			Debug.Log(other.gameObject.name);
			Player.scoreVal += other.gameObject.GetComponent<fruit>().fruitVal;
			Debug.Log(Player.scoreVal);

			fruit_slice.Play();
			Destroy(other.gameObject);			
			StartCoroutine("Dissolve");
		}
		
	}

	IEnumerator Dissolve()
	{
		GameObject p1 = Instantiate(parts) as GameObject;
		GameObject p2 = Instantiate(parts) as GameObject;
		p1.transform.position = transform.position + new Vector3(spread / divFactor, 0, 0);
		p2.transform.position = transform.position + new Vector3(-spread / divFactor, 0, 0);
		yield return new WaitForSeconds(0.1f);
		Destroy(p1);
		Destroy(p2);
	}
	/* Start is called before the first frame update
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	*/
}
