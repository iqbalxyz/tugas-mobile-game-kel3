using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GabunganRoket : MonoBehaviour {

	public int jumlahGabunganRoket = 5;
	public GameObject roketPrefab;
	public float spawnRate = 4f;
	public float roketMin = -1f;
	public float roketMax = 3.5f;

	private  GameObject[] roket;
	private Vector2 objectPoolPos = new Vector2 (-15f, -25f);
	private float timeSinceLastSpawn;
	private float spawnXPos = 10f;
	private int currentRoket = 0;

	// Use this for initialization
	void Start () {
		roket = new GameObject[jumlahGabunganRoket];

		for (int i = 0; i < jumlahGabunganRoket; i++) {
			roket [i] = (GameObject)Instantiate (roketPrefab, objectPoolPos, Quaternion.identity);
		}
	}

	// Update is called once per frame
	void Update () {
		timeSinceLastSpawn += Time.deltaTime;
		if (GameController.instance.gameOver == false && timeSinceLastSpawn >= spawnRate) {
			timeSinceLastSpawn = 0;
			float spawnYPos = Random.Range (roketMin, roketMax);
			roket [currentRoket].transform.position = new Vector2 (spawnXPos, spawnYPos);
			currentRoket++;

			if (currentRoket >= jumlahGabunganRoket) {
				currentRoket = 0;
			}
		}
	}
}
