using UnityEngine;
using UnityEngine.UI;

public class TranslateText : MonoBehaviour
{
	public string[] translation;

	public int newSize;

	private void Start()
	{
		int num = PlayerPrefs.GetInt("Language");
		if (num > 0)
		{
			GetComponent<Text>().text = translation[num - 1];
			if (newSize > 0)
			{
				GetComponent<Text>().fontSize = newSize;
			}
		}
	}
}
