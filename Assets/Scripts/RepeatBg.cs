using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBg : MonoBehaviour {

	private BoxCollider2D coll;
	private Rigidbody2D body;
	private float width;
	private float speed = -3f;

	// Use this for initialization
	void Start () {
		coll = GetComponent<BoxCollider2D> ();
		body = GetComponent<Rigidbody2D> ();

		width = coll.size.x;
		body.velocity = new Vector2 (speed, 0);
	}
	
	// Update is called once per frame
	void Update () {
		if (transform.position.x < -width) {
			Reposisi ();
		}

		if (GameController.instance.gameOver == true) {
			StopBackground ();
		}

		if (GameController.instance.isBanzai == true) {
			StopBackground ();
		}
	}

	private void Reposisi(){
		Vector2 vector = new Vector2 (width * 2f, 0);
		transform.position = (Vector2)transform.position + vector;
	}

	private void StopBackground () {
		gameObject.GetComponent<RepeatBg> ().enabled = false;
	}
		
}
