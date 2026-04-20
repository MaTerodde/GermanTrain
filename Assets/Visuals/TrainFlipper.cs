using UnityEngine;
using System.Collections;

public class TrainFlipper : MonoBehaviour
{
    public GameObject trainRef;
    bool currentlyClicked = false;


    private void OnMouseDown()
    {
        if (currentlyClicked == true)
        {
            return;
        }

        currentlyClicked = true;
        trainRef.GetComponent<Zug>().drehen = true;
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {

        for (int i = 0; i < 25; i++)
        {
            gameObject.transform.parent.localScale -= Vector3.one * 0.5f * Time.deltaTime;
            yield return null;
        }
        for (int i = 0; i < 25; i++)
        {

            gameObject.transform.parent.localScale += Vector3.one * 0.5f * Time.deltaTime;
            yield return null;
        }
        yield return null;
        currentlyClicked = false;
    }
}
