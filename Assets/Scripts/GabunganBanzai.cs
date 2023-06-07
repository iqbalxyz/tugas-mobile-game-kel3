using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GabunganBanzai : MonoBehaviour {

	public GameObject banzaiPrefab1, banzaiPrefab2;
	public float minY, maxY;

	float timer;
	public float maxTime;

	void Start () {
		SpawnBanzai1 ();
		SpawnBanzai2 ();
	}

	void Update () {
		timer += Time.deltaTime;
		if (timer >= maxTime) {
			SpawnBanzai1 ();
			SpawnBanzai2 ();
			timer = 0;
		}

		if (GameController.instance.gameOver == true) {
			StopBanzai ();
		}

		if (GameController.instance.isBanzai == true) {
			StopBanzai ();
		}
	}

	void SpawnBanzai1 (){
		float randYPos = Random.Range (minY, maxY);

		GameObject newBanzai1 = Instantiate (banzaiPrefab1);
		newBanzai1.transform.position = new Vector2 (transform.position.x, randYPos);
	}

	void SpawnBanzai2 (){
		float randYPos = Random.Range (minY, maxY);

		GameObject newBanzai2 = Instantiate (banzaiPrefab2);
		newBanzai2.transform.position = new Vector2 (transform.position.x, randYPos);
	}

	private void StopBanzai () {
		gameObject.GetComponent<GabunganBanzai> ().enabled = false;
	}
}