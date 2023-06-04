using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PressToStart : MonoBehaviour {

	public string scene;

	private bool loadLock;

	// Use this for initialization
	void Start () {

	}

	// Update is called once per frame
	void Update () {

		if (Input.GetKey(KeyCode.Space) && !loadLock) {
			LoadScene ();
		}

	}

	void LoadScene(){
		loadLock = true;
		SceneManager.LoadScene (scene);
	}
}
