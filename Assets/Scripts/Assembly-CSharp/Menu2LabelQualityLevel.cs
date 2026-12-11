using UnityEngine;

public class Menu2LabelQualityLevel : MonoBehaviour
{
	private void Update()
	{
		int num = PlayerPrefs.GetInt("tmpQualitySettings");
		GetComponent<TextMesh>().text = QualitySettings.names[num].ToString();
	}
}
