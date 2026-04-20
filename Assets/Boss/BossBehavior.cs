using System.Collections;
using TMPro;
using UnityEngine;

public class BossBehavior : MonoBehaviour
{

    public Sprueche sprueche;
    private TextMeshProUGUI textUI;
    private TextMeshProUGUI explUI;
    private TextMeshProUGUI verspUI;

    public bool reihenfolge = false;
    public float spruchlaenge;
    public float spruchpause;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textUI = gameObject.transform.GetChild(0).GetChild(0).GetComponent<TMPro.TextMeshProUGUI>();
        explUI = gameObject.transform.GetChild(2).GetChild(3).GetComponent<TMPro.TextMeshProUGUI>();
        verspUI = gameObject.transform.GetChild(2).GetChild(1).GetComponent<TMPro.TextMeshProUGUI>();
        StartCoroutine(SagSprueche());

    }

    private IEnumerator SagSprueche()
    {
        if (reihenfolge)
        {
            for (int i = 0; i < sprueche.sprueche.Count; i++)
            {
                string spruch = sprueche.sprueche[i];
                textUI.text = spruch;
                yield return new WaitForSeconds(spruchlaenge);
                textUI.text = "";
                yield return new WaitForSeconds(spruchpause);
            }
        }
        else
        {
            while (true)
            {
                int randomIndex = Random.Range(0, sprueche.sprueche.Count);
                string spruch = sprueche.sprueche[randomIndex];
                textUI.text = spruch;
                yield return new WaitForSeconds(spruchlaenge);
                textUI.text = "";
                yield return new WaitForSeconds(spruchpause);
            }
        }
    }

    private IEnumerator AnimateBoss()
    {
        yield return null;

        for (int i = 0; i < 4; i++)
        {
            gameObject.transform.Find("BossPanel").transform.Rotate(new Vector3(0, 0, -10));

            yield return new WaitForSeconds(0.2f);

            gameObject.transform.Find("BossPanel").transform.Rotate(new Vector3(0, 0, 20));

            yield return new WaitForSeconds(0.2f);

            gameObject.transform.Find("BossPanel").transform.Rotate(new Vector3(0, 0, -gameObject.transform.Find("BossPanel").transform.rotation.eulerAngles.z));
        }
        
        gameObject.transform.Find("BossPanel").transform.Rotate(new Vector3(0, 0, -gameObject.transform.Find("BossPanel").transform.rotation.eulerAngles.z));
    }


    public void SetExplosion(float explosionIndex)
    {
        explUI.text = explosionIndex.ToString() + " / 5";
    }

    public void SetVerspaetung(float percentVerspaetung)
    {
                verspUI.text = percentVerspaetung + "% / 20%";
    }
}