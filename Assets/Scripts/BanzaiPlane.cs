using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BanzaiPlane : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void OnTriggerEnter2D (Collider2D col) {
		if (col.gameObject.CompareTag ("Player")) {
			Destroy (gameObject);
		} else if (col.gameObject.CompareTag ("BanzaiBarrier")) {
			SoundManagerScript.PlaySound ("banzai");
			SoundManagerScript.PlaySound ("scream");
		}
	}
}
