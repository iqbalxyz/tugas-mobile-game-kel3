using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Pesawat : MonoBehaviour {

	public float upFoce = 120f;

	public BulletBehaviour peluru;
	public Transform launchOffset;

	private bool isDead = false;
	private Rigidbody2D body;

	// Use this for initialization
	void Start () {    
		body = GetComponent<Rigidbody2D> ();
	}

	// Update is called once per frame
	void Update () {
		if (isDead == false) {
			if (Input.GetKey (KeyCode.Space)) {
				body.velocity = Vector2.zero;
				body.AddForce (new Vector2 (0, upFoce));
			}

			if (Input.GetMouseButtonDown(0) || Input.GetKey(KeyCode.RightShift)){
				Instantiate (peluru, launchOffset.position, transform.rotation);
			}
		}


	}

	void OnCollisionEnter2D (){
		isDead = true;
		GameController.instance.Hancur ();
	}

	private void OnTriggerEnter2D (Collider2D coll){
		if (coll.CompareTag ("Peluru")) {
			isDead = true;
			GameController.instance.Hancur ();
		}
	}

}