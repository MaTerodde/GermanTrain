using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ZugErsteller : MonoBehaviour
{
    public Zuege_SO zuege;
    public List<GameObject> zuege_Gameobjects;
    public GameObject zugPrefab;
    private GameObject erstellen;
    public Dictionary<string, Node> nodeMap;
    public Dictionary<string, string> nodeNameToId;

    public int minZeitInsgesamt=0;
    public int currentZeitInsgesamt=0;
    public float explosionen=0;
    public float prozentVerspaetung=0;

    public int akzeptableVerspaetungInProzent=20;
    public int akzeptableExplosionen=5;

    private GameObject bossRef;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 75;
        erstellen =GameObject.Find("Erstellen");
        nodeMap=erstellen.GetComponent<Erstellen>().nodeMap;
        nodeNameToId = erstellen.GetComponent<Erstellen>().nodeNameToId;
        bossRef = GameObject.Find("BossCanvas");
        StartCoroutine(Verwalter());
    }

    public IEnumerator Verwalter()
    {
        float gesamtZeit = 0;
        for (int i = 0; i < zuege.zuege.Count; i++)
        {
            gesamtZeit += zuege.zuege[i].sekundenNachLetztemZug;
        }
        StartCoroutine(Zugersteller());
        yield return new WaitForSeconds(gesamtZeit);
        StartCoroutine(Verwalter());
        yield return null;
    }

    public IEnumerator Zugersteller()
    {
        Debug.Log(zuege.zuege.Count);

        // Randomized TrainSpawns
        List<EinzelnerZug> randomizedTrains = new List<EinzelnerZug>();
        randomizedTrains.AddRange(zuege.zuege);
        
        for (int i = 0; i < zuege.zuege.Count; i++)
        {
            int randomNumber = Random.Range(0, zuege.zuege.Count);
            EinzelnerZug einzelnerZug = randomizedTrains[randomNumber];

            randomizedTrains.RemoveAt(randomNumber);
            randomizedTrains.Add(einzelnerZug);
            
        }

        for (int i = 0; i < zuege.zuege.Count; i++)
        {
            float zeitUmwandlung = randomizedTrains[i].sekundenNachLetztemZug / Time.fixedDeltaTime;
            yield return new WaitForSeconds(zeitUmwandlung);

            Node startNode = erstellen.GetComponent<Erstellen>().Nodefinder(randomizedTrains[i].startNodeNamen);
            Node naechsterNode = erstellen.GetComponent<Erstellen>().Nodefinder(randomizedTrains[i].naechsterNodeNamen);
            Node zielNode = erstellen.GetComponent<Erstellen>().Nodefinder(randomizedTrains[i].zielNodeNamen);

            GameObject zugGameObject = Instantiate(zugPrefab, transform);
            zugGameObject.GetComponent<Zug>().SetzeReise(startNode, naechsterNode, zielNode, randomizedTrains[i].zeitProAbschnitt, randomizedTrains[i].name);
            zugGameObject.GetComponent<Zug>().visualPrefab = randomizedTrains[i].image;
            zugGameObject.GetComponent<Zug>().startZeit = (int)Time.timeSinceLevelLoad;
            zugGameObject.name = randomizedTrains[i].name;
            zuege_Gameobjects.Add(zugGameObject);
        }

        /*
        foreach (EinzelnerZug zug in zuege.zuege)
        {
            float zeitUmwandlung = zug.sekundenNachLetztemZug/Time.fixedDeltaTime;
            yield return new WaitForSeconds(zeitUmwandlung);

            Node startNode = erstellen.GetComponent<Erstellen>().Nodefinder(zug.startNodeNamen);
            Node naechsterNode = erstellen.GetComponent<Erstellen>().Nodefinder(zug.naechsterNodeNamen);
            Node zielNode = erstellen.GetComponent<Erstellen>().Nodefinder(zug.zielNodeNamen);

            GameObject zugGameObject = Instantiate(zugPrefab, transform);
            zugGameObject.GetComponent<Zug>().SetzeReise(startNode, naechsterNode, zielNode,zug.zeitProAbschnitt,zug.name);
            zugGameObject.GetComponent<Zug>().visualPrefab = zug.image;
            zugGameObject.name = zug.name;
            zuege_Gameobjects.Add(zugGameObject);
        }
        */
        yield return null;
    }

    public void ErstelleZug()
    {
        foreach (var zug in zuege.zuege)
        {
            var zugGameObject = Instantiate(zugPrefab, transform);
            zugGameObject.name = zug.name;
            zuege_Gameobjects.Add(zugGameObject);
        }
    }


    public void ZugEndeMelden(bool istExplodiert, int minZeit, int currentZeit)
    {
        if (istExplodiert)
        {
            explosionen+=0.5f;
        }
        else
        {
            currentZeitInsgesamt += currentZeit;
            minZeitInsgesamt += minZeit;
            prozentVerspaetung = (float)(currentZeitInsgesamt - minZeitInsgesamt) / minZeitInsgesamt * 100;
        }
        if (bossRef != null)
        {
            bossRef.GetComponent<BossBehavior>().SetExplosion(explosionen);
            bossRef.GetComponent<BossBehavior>().SetVerspaetung(prozentVerspaetung);
        }
        CheckEndCondition();
    }

    private void CheckEndCondition()
    {
        if (Time.timeSinceLevelLoad > 60 && prozentVerspaetung > akzeptableVerspaetungInProzent || explosionen > akzeptableExplosionen || Time.timeSinceLevelLoad > 600)
        {
            StartCoroutine(Ende());
        }
    }

    private IEnumerator Ende()
    { 
        GameObject.Find("EndMain").transform.GetChild(0).gameObject.SetActive(true);
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene("MainMenu");
    }


    // Update is called once per frame
    void Update()
    {

    }
}
