using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BanzaiPlane : MonoBehaviour {

	private Animator anim;

	// Use this for initialization
	void Start () {
		anim = GetComponent<Animator> ();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void OnTriggerEnter2D (Collider2D col) {
		if (col.gameObject.CompareTag ("Player")) {
			anim.SetTrigger ("BanzaiLedak");
			Destroy (gameObject, 0.2f);

		} else if (col.gameObject.CompareTag ("Peluru")) {
			anim.SetTrigger ("BanzaiLedak");
			Destroy (gameObject, 0.2f);

		} else if (col.gameObject.CompareTag ("BanzaiBarrier")) {
			SoundManagerScript.PlaySound ("banzai");
			SoundManagerScript.PlaySound ("scream");

		} else if (col.gameObject.CompareTag ("Barrier")) {
			Destroy (gameObject);
		}
	}
}
