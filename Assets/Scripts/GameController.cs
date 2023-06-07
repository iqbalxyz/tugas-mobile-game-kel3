using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour {

	public static GameController instance;
	public GameObject gameOverText;
	public GameObject diBanzai;
	public bool gameOver = false;
	public bool isBanzai = false;
	public float scrollSpeed = -1.5f;
	public Text scoreText;

	private int score = 0;

	void Awake (){
		if (instance == null) {
			instance = this;
		} else if (instance != this){
			Destroy (gameObject);
		}
	}

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if (gameOver == true && Input.GetKey (KeyCode.Space)) {
			SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
		}

		if (isBanzai == true && Input.GetKey (KeyCode.Space)) {
			SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
		}
	}

	public void PesawatSkor () {
		if(gameOver){
			return;
		}
		score++;
		scoreText.text = "Score: " + score.ToString ();
	}

	public void Hancur () {
		gameOverText.SetActive (true);
		gameOver = true;
	}

	public void Banzai () {
		diBanzai.SetActive (true);
		isBanzai = true;
	}

}
