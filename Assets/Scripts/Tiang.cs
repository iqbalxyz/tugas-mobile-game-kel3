using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tiang : MonoBehaviour {

	private void OnTriggerEnter2D(Collider2D other) {
		if (other.GetComponent<Pesawat> () != null) {
			GameController.instance.PesawatSkor ();
		}
	}
}
