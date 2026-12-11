using UnityEngine;

public class Menu2OptionVideoApply : MonoBehaviour
{
	public Color overColor;

	public Color exitColor;

	private void Start()
	{
		base.gameObject.AddComponent<BoxCollider>();
		int qualityLevel = PlayerPrefs.GetInt("qualitySettings");
		int num = PlayerPrefs.GetInt("fullScreen");
		int num2 = PlayerPrefs.GetInt("resolution");
		QualitySettings.SetQualityLevel(qualityLevel);
		int num3 = 0;
		int num4 = 0;
	}

	private void OnMouseDown()
	{
		int num = PlayerPrefs.GetInt("tmpQualitySettings");
		int num2 = PlayerPrefs.GetInt("tmpFullScreen");
		int num3 = PlayerPrefs.GetInt("tmpResolution");
		PlayerPrefs.SetInt("qualitySettings", num);
		PlayerPrefs.SetInt("fullScreen", num2);
		PlayerPrefs.SetInt("resolution", num3);
		QualitySettings.SetQualityLevel(num);
		int width = 0;
		int height = 0;
		if (num3 == 0)
		{
			width = 640;
			height = 480;
		}
		if (num3 == 1)
		{
			width = 800;
			height = 480;
		}
		if (num3 == 2)
		{
			width = 800;
			height = 600;
		}
		if (num3 == 3)
		{
			width = 1024;
			height = 600;
		}
		if (num3 == 4)
		{
			width = 1024;
			height = 768;
		}
		if (num3 == 5)
		{
			width = 1280;
			height = 768;
		}
		if (num3 == 6)
		{
			width = 1280;
			height = 960;
		}
		if (num3 == 7)
		{
			width = 1360;
			height = 768;
		}
		if (num3 == 8)
		{
			width = 1366;
			height = 768;
		}
		if (num3 == 9)
		{
			width = 1600;
			height = 900;
		}
		bool fullscreen = false;
		if (num2 == 1)
		{
			fullscreen = true;
		}
		Screen.SetResolution(width, height, fullscreen);
	}

	private void OnMouseOver()
	{
		GetComponent<Renderer>().material.color = overColor;
	}

	private void OnMouseExit()
	{
		GetComponent<Renderer>().material.color = exitColor;
	}
}
