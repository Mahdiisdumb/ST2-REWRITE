using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SCENETELEUNDERSEC : MonoBehaviour {

	public int SCENE;
	public float time;

	void Update () {
		time -= Time.deltaTime;
		if (time <= 0) {
			SceneManager.LoadScene (SCENE);
		} else {
			return;
		}
	}
}
