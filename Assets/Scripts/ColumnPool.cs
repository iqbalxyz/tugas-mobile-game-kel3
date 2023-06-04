using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColumnPool : MonoBehaviour {

	public int tiangPoolSize = 5;
	public GameObject tiangPrefab;
	public float spawnRate = 4f;
	public float tiangMin = -1f;
	public float tiangMax = 3.5f;

	private  GameObject[] tiang;
	private Vector2 objectPoolPos = new Vector2 (-15f, -25f);
	private float timeSinceLastSpawn;
	private float spawnXPos = 10f;
	private int currentTiang = 0;

	// Use this for initialization
	void Start () {
		tiang = new GameObject[tiangPoolSize];

		for (int i = 0; i < tiangPoolSize; i++) {
			tiang [i] = (GameObject)Instantiate (tiangPrefab, objectPoolPos, Quaternion.identity);
		}
	}
	
	// Update is called once per frame
	void Update () {
		timeSinceLastSpawn += Time.deltaTime;
		if (GameController.instance.gameOver == false && timeSinceLastSpawn >= spawnRate) {
			timeSinceLastSpawn = 0;
			float spawnYPos = Random.Range (tiangMin, tiangMax);
			tiang [currentTiang].transform.position = new Vector2 (spawnXPos, spawnYPos);
			currentTiang++;

			if (currentTiang >= tiangPoolSize) {
				currentTiang = 0;
			}
		}
	}
}
