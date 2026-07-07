using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitSpawn : MonoBehaviour
{
	[Range(1,4)]
	public int type = 1;
	public List<GameObject> fruitPrefab = new List<GameObject>();
	GameObject active_cannon_muzzle;
	Transform spawnPoint;
	public float spawnDelay = 0.5f;
	public float speed = 7f;
	public float MaxSpread = 6f;
	public float MinSpread = 5f;
	private CannonSelectorScript cannonObj;

	void Start()
	{
		//obj = gameObject;
		spawnPoint = transform;
		StartCoroutine("SpawnFruit");
	}

	IEnumerator SpawnFruit()
	{
		do
		{
			if (gameObject.activeSelf)
			{
				spawnPoint = transform;
				GameObject obj = Instantiate(fruitPrefab[Random.Range(0, fruitPrefab.Count)], spawnPoint.position, spawnPoint.rotation);
				Rigidbody rb = obj.GetComponent<Rigidbody>();
				switch (type)
				{
					case 1:
						rb.velocity = (gameObject.GetComponentInParent<Transform>().forward)/*active_cannon_muzzle.GetComponentInParent<Transform>().forward */+ new Vector3(Random.Range(MinSpread, MaxSpread), speed, Random.Range(MinSpread, MaxSpread));//(x,y,z)
						break;
					case 2:
						rb.velocity = (gameObject.GetComponentInParent<Transform>().forward)/*active_cannon_muzzle.GetComponentInParent<Transform>().forward */+ new Vector3(Random.Range(-MaxSpread, -MinSpread), speed, Random.Range(MinSpread, MaxSpread));//(-x,y,z)
						break;
					case 3:
						rb.velocity = (gameObject.GetComponentInParent<Transform>().forward)/*active_cannon_muzzle.GetComponentInParent<Transform>().forward */+ new Vector3(Random.Range(MinSpread, MaxSpread), speed, Random.Range(-MaxSpread, -MinSpread));//(x,y,-z)
						break;
					case 4:
						rb.velocity = (gameObject.GetComponentInParent<Transform>().forward)/*active_cannon_muzzle.GetComponentInParent<Transform>().forward */+ new Vector3(Random.Range(-MaxSpread, -MinSpread), speed, Random.Range(-MaxSpread, -MinSpread));//(-x,y,-z)
						break;
					default:
						rb.velocity = (gameObject.GetComponentInParent<Transform>().forward)/*active_cannon_muzzle.GetComponentInParent<Transform>().forward */+ new Vector3(Random.Range(MinSpread, MaxSpread), speed, Random.Range(MinSpread, MaxSpread));//(x,y,z)
						break;
				}

				rb.useGravity = true;
				gameObject.GetComponent<Transform>().localRotation = gameObject.GetComponentInParent<Transform>().rotation;
				//Quaternion.Euler(gameObject.GetComponentInParent<Transform>().rotation.x, gameObject.GetComponentInParent<Transform>().rotation.y, gameObject.GetComponentInParent<Transform>().rotation.z) *
				//Vector3 pos = transform.position;
				//pos.x += Random.Range(0f, spread);
				//pos.z += Random.Range(0f, spread);
				//obj.transform.position = pos;
			}
			yield return new WaitForSeconds(spawnDelay);
		} while(true) ;
	}
}
