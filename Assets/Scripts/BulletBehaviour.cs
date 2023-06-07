using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehaviour : MonoBehaviour {

	public float speed = 4.5f;


	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		transform.position += transform.right * Time.deltaTime * speed;
	}

	private void OnCollisionEnter2D (Collision2D collision){
		Destroy (gameObject);
	}

	private void OnTriggerEnter2D (Collider2D coll){
		if (coll.CompareTag ("Roket") || coll.CompareTag("Kamikaze")) {
			Destroy (coll.gameObject, 0.2f);
			Destroy (gameObject);
		}
	}
}
