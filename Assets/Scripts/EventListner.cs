using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventListner : MonoBehaviour
{
	private Renderer _renderer;
    // Start is called before the first frame update
    void Start()
    {
		_renderer = gameObject.GetComponent<Renderer>();
    }

	public void OnEnter()
	{
		_renderer.material.color = Color.red;
	}

	public void OnExit()
	{
		_renderer.material.color = Color.white;
	}

	public void OnGrab()
	{
		Transform pointerTransform = GvrPointerInputModule.Pointer.PointerTransform;
		transform.SetParent(pointerTransform, true);
	}
	public void OnRelease()
	{
		transform.SetParent(null, true);
	}
	// Update is called once per frame
	void Update()
    {
        
    }
}
