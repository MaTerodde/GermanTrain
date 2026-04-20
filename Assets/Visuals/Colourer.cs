using UnityEngine;

public class Colourer : MonoBehaviour
{
    public Color newColor = Color.red;

    public void ReColour()
    {
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            if (gameObject.transform.GetChild(i).TryGetComponent<SpriteRenderer>(out SpriteRenderer sR))
            {
                sR.color = newColor;
            }
            if (gameObject.transform.GetChild(i).TryGetComponent<LineRenderer>(out LineRenderer lR))
            {
                lR.SetColors(newColor, newColor);
            }
        }
    }

    public void ResetColour()
    {
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            if (gameObject.transform.GetChild(i).TryGetComponent<SpriteRenderer>(out SpriteRenderer sR))
            {
                sR.color = Color.white;
            }
            if (gameObject.transform.GetChild(i).TryGetComponent<LineRenderer>(out LineRenderer lR))
            {
                lR.SetColors(Color.white, Color.white);
            }
        }
    }
}

