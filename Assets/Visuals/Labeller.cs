using TMPro;
using UnityEngine;

public class Labeller : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string componentName = GetComponent<Referencer>().refName;

        TMP_Text textComponent = gameObject.transform.Find("Canvas").Find("Text (TMP)").GetComponent<TMP_Text>();

        textComponent.text = componentName;
    }
}
