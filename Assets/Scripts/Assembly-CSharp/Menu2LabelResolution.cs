using UnityEngine;

public class Menu2LabelResolution : MonoBehaviour
{
	private void Update()
	{
		int num = PlayerPrefs.GetInt("tmpResolution");
		int num2 = 0;
		int num3 = 0;
		if (num == 0)
		{
			num2 = 640;
			num3 = 480;
		}
		if (num == 1)
		{
			num2 = 800;
			num3 = 480;
		}
		if (num == 2)
		{
			num2 = 800;
			num3 = 600;
		}
		if (num == 3)
		{
			num2 = 1024;
			num3 = 600;
		}
		if (num == 4)
		{
			num2 = 1024;
			num3 = 768;
		}
		if (num == 5)
		{
			num2 = 1280;
			num3 = 768;
		}
		if (num == 6)
		{
			num2 = 1280;
			num3 = 960;
		}
		if (num == 7)
		{
			num2 = 1360;
			num3 = 768;
		}
		if (num == 8)
		{
			num2 = 1366;
			num3 = 768;
		}
		if (num == 9)
		{
			num2 = 1600;
			num3 = 900;
		}
		GetComponent<TextMesh>().text = num2 + "/" + num3;
	}
}
