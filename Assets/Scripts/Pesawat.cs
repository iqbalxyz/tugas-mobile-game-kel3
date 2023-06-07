using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Pesawat : MonoBehaviour {

	public float upFoce = 150f;

	public BulletBehaviour peluru;
	public Transform launchOffset;

	private bool isDead = false;
	private Rigidbody2D body;
	private Animator anim;

	// Use this for initialization
	void Start () {    
		body = GetComponent<Rigidbody2D> ();
		anim = GetComponent<Animator> ();
	}

	// Update is called once per frame
	void Update () {
		if (isDead == false) {
			if (Input.GetKey (KeyCode.Space)) {
				body.velocity = Vector2.zero;
				body.AddForce (new Vector2 (0, upFoce));
				SoundManagerScript.PlaySound ("jump");
			}

			if (Input.GetMouseButtonDown(0) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftShift)){
				Instantiate (peluru, launchOffset.position, transform.rotation);
				SoundManagerScript.PlaySound ("shoot");
			}
		}
	}

	void OnCollisionEnter2D (){
		isDead = true;
		GameController.instance.Hancur ();
		SoundManagerScript.PlaySound ("hit");
		Ledak ();
	}

	private void OnTriggerEnter2D (Collider2D coll){
		if (coll.CompareTag ("Roket")) {
			isDead = true;
			GameController.instance.Hancur ();
			SoundManagerScript.PlaySound ("hit");
			Ledak ();
		}

		if (coll.CompareTag ("Kamikaze")) {
			isDead = true;
			GameController.instance.Banzai ();
			SoundManagerScript.PlaySound ("hit");
			Ledak ();
		}
	}

	private void Ledak (){
		anim.SetTrigger ("Ledak");
		Destroy(gameObject.GetComponent<PolygonCollider2D>());
	}
}