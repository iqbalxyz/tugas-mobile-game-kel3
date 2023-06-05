using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimasiKnalpot : MonoBehaviour {

	private Animator anim;

	public static AnimasiKnalpot instance;
	private bool isDead = false;

	void Awake (){
		if (instance == null) {
			instance = this;
		} else if (instance != this){
			Destroy (gameObject);
		}
	}

	// Use this for initialization
	void Start () {
		anim = GetComponent<Animator> ();
	}
	
	// Update is called once per frame
	void Update () {
		if (isDead == false) {
			if (Input.GetKey (KeyCode.Space)) {
				Terbang ();
			}
		}
	}

	public void Terbang (){
		if (GameController.instance.gameOver == false) {
			anim.SetTrigger ("Fly");
		}

	}

	void OnCollisionEnter2D (){
		isDead = true;
	}

	void OnTriggerEnter2D () {
		isDead = true;
	}
}
