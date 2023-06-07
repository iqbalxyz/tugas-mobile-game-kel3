using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GabunganBanzai : MonoBehaviour {

	public GameObject banzaiPrefab;
	public float minY, maxY;

	float timer;
	public float maxTime;

	void Start () {
		SpawnBanzai ();
	}

	void Update () {
		timer += Time.deltaTime;
		if (timer >= maxTime) {
			SpawnBanzai ();
			timer = 0;
		}

		if (GameController.instance.gameOver == true) {
			StopBanzai ();
		}

		if (GameController.instance.isBanzai == true) {
			StopBanzai ();
		}
	}

	void SpawnBanzai (){
		float randYPos = Random.Range (minY, maxY);

		GameObject newRocket = Instantiate (banzaiPrefab);
		newRocket.transform.position = new Vector2 (transform.position.x, randYPos);
	}

	private void StopBanzai () {
		gameObject.GetComponent<GabunganBanzai> ().enabled = false;
	}
}