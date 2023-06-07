using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GabunganRoket : MonoBehaviour {

	public GameObject rocketPrefab;
	public float minY, maxY;

	float timer;
	public float maxTime;

	void Start () {
		SpawnRocket ();
	}

	void Update () {
		timer += Time.deltaTime;
		if (timer >= maxTime) {
			SpawnRocket ();
			timer = 0;
		}

		if (GameController.instance.gameOver == true) {
			StopRocket ();
		}

		if (GameController.instance.isBanzai == true) {
			StopRocket ();
		}
	}

	void SpawnRocket (){
		float randYPos = Random.Range (minY, maxY);

		GameObject newRocket = Instantiate (rocketPrefab);
		newRocket.transform.position = new Vector2 (transform.position.x, randYPos);
	}

	private void StopRocket () {
		gameObject.GetComponent<GabunganRoket> ().enabled = false;
	}
}