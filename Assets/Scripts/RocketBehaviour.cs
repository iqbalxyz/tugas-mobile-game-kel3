using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketBehaviour : MonoBehaviour {

	private Animator anim;

	public static AnimasiKnalpot instance;

	// Use this for initialization
	void Start () {
		anim = GetComponent<Animator> ();
	}

	// Update is called once per frame
	void Update () {

	}

	void OnTriggerEnter2D (Collider2D col) {
		if (col.gameObject.CompareTag ("Peluru")) {
			anim.SetTrigger ("Duar");
			Destroy (gameObject, 0.2f);
		} else if (col.gameObject.CompareTag ("Player")) {
			Destroy (gameObject);
		}
	}
}
