using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeluruPool : MonoBehaviour {

	public int peluruPoolSize = 5;
	public GameObject peluruPrefab;
	public float spawnRate = 4f;
	public float peluruMin = -1f;
	public float peluruMax = 3.5f;

	private  GameObject[] peluru;
	private Vector2 objectPoolPos = new Vector2 (-15f, -25f);
	private float timeSinceLastSpawn;
	private float spawnXPos = 10f;
	private int currentPeluru = 0;

	// Use this for initialization
	void Start () {
		peluru = new GameObject[peluruPoolSize];

		for (int i = 0; i < peluruPoolSize; i++) {
			peluru [i] = (GameObject)Instantiate (peluruPrefab, objectPoolPos, Quaternion.identity);
		}
	}

	// Update is called once per frame
	void Update () {
		timeSinceLastSpawn += Time.deltaTime;
		if (GameController.instance.gameOver == false && timeSinceLastSpawn >= spawnRate) {
			timeSinceLastSpawn = 0;
			float spawnYPos = Random.Range (peluruMin, peluruMax);
			peluru [currentPeluru].transform.position = new Vector2 (spawnXPos, spawnYPos);
			currentPeluru++;

			if (currentPeluru >= peluruPoolSize) {
				currentPeluru = 0;
			}
		}
	}
}
