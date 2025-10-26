using UnityEngine;

public class ColorScirpt : MonoBehaviour
{

    public static ColorScirpt Instance;

    public Color curColor;
    public Color[] availableColors;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (availableColors.Length > 0)
                curColor = availableColors[0];
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeColor()
    {
        if (availableColors.Length == 0) return;

        // pick a new color different from current
        Color newColor;
        do
        {
            newColor = availableColors[Random.Range(0, availableColors.Length)];
        } while (newColor == curColor && availableColors.Length > 1);

        curColor = newColor;
    }
}
