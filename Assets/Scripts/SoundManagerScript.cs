using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManagerScript : MonoBehaviour {

	public static AudioClip playerHitSound, shootSound, jumpSound, menuSound, banzaiSound, screamSound;
	static AudioSource audioSrc;

	// Use this for initialization
	void Start () {
		playerHitSound = Resources.Load<AudioClip> ("hit");
		shootSound = Resources.Load<AudioClip> ("shoot");
		jumpSound = Resources.Load<AudioClip> ("jump");
		menuSound = Resources.Load<AudioClip> ("menu");
		banzaiSound = Resources.Load<AudioClip> ("banzai");
		screamSound = Resources.Load<AudioClip> ("scream");

		audioSrc = GetComponent<AudioSource> ();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public static void PlaySound(string clip) {
		switch (clip) {
		case "hit":
			audioSrc.PlayOneShot (playerHitSound);
			break;
		case "jump":
			audioSrc.PlayOneShot (jumpSound);
			break;
		case "shoot":
			audioSrc.PlayOneShot (shootSound);
			break;
		case "banzai":
			audioSrc.PlayOneShot (banzaiSound);
			break;
		case "scream":
			audioSrc.PlayOneShot (screamSound);
			break;
		}
	}
}
