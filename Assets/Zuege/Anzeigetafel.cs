using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Anzeigetafel : MonoBehaviour
{
    private GameObject zugErstellerRef;
    private List<GameObject> trains;
    public GameObject DisplayText;
    public GameObject EstimatedTimeGrid;
    public GameObject ActualTimeGrid;
    public GameObject TrainNameGrid;
    public GameObject DeparturesGrid;
    public GameObject ArrivalsGrid;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        zugErstellerRef = GameObject.Find("ZugErsteller");
        EstimatedTimeGrid = this.transform.GetChild(2).gameObject;
        ActualTimeGrid = this.transform.GetChild(3).gameObject;
        TrainNameGrid = this.transform.GetChild(4).gameObject;
        DeparturesGrid = this.transform.GetChild(5).gameObject;
        ArrivalsGrid = this.transform.GetChild(6).gameObject;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void GetGameObjects()
    {
        trains = new List<GameObject>();
        for (int i = 1; i < zugErstellerRef.transform.childCount; i++)
        {
            trains.Add(zugErstellerRef.transform.GetChild(i).gameObject);
        }
    }

    private void FixedUpdate()
    {
        ClearBoard();
        GetGameObjects();
        if(trains == null) return;

        foreach (GameObject train in trains)
        {
            addToBoard(Mathf.RoundToInt(train.GetComponent<Zug>().startZeit), Mathf.RoundToInt(train.GetComponent<Zug>().minZeit), train.GetComponent<Zug>().abschnitteDurchfahren, train.GetComponent<Zug>().zugName,train.GetComponent<Zug>().start.name, train.GetComponent<Zug>().ziel.name);
        }
    }

        
    void addToBoard(int startTime, int estimatedTime, int currentTime, string trainName, string departureName, string destinationName)
    {
        int estimatedArrivalTime = startTime + estimatedTime;
        GameObject Ref = Instantiate(DisplayText, EstimatedTimeGrid.transform);
        Ref.GetComponent<TMPro.TextMeshProUGUI>().text= zeitString(startTime * 5);

        Ref = Instantiate(DisplayText, ActualTimeGrid.transform);
        Ref.GetComponent<TMPro.TextMeshProUGUI>().text = zeitString((startTime + estimatedTime) * 5);
        if (startTime + currentTime > estimatedArrivalTime) {
            Ref.GetComponent<TMPro.TextMeshProUGUI>().color = new Color(1f, 0f, 0f);
        }


        Ref = Instantiate(DisplayText, TrainNameGrid.transform);
        Ref.GetComponent<TMPro.TextMeshProUGUI>().text = trainName.ToString();

        Ref = Instantiate(DisplayText, DeparturesGrid.transform);
        Ref.GetComponent<TMPro.TextMeshProUGUI>().text = departureName.ToString();

        Ref = Instantiate(DisplayText, ArrivalsGrid.transform);
        Ref.GetComponent<TMPro.TextMeshProUGUI>().text = destinationName.ToString();
    }


    void ClearBoard() {
        int childCount = EstimatedTimeGrid.transform.childCount;
        for (int i = 1; i < childCount; i++)
        {
            DestroyImmediate(EstimatedTimeGrid.transform.GetChild(1).gameObject);
            DestroyImmediate(ActualTimeGrid.transform.GetChild(1).gameObject);
            DestroyImmediate(TrainNameGrid.transform.GetChild(1).gameObject);
            DestroyImmediate(DeparturesGrid.transform.GetChild(1).gameObject);
            DestroyImmediate(ArrivalsGrid.transform.GetChild(1).gameObject);
        }
    }


    private string zeitString(int minute)
    {
        int startZeit = 720;
        int restMinuten = minute % 60;
        int stunden = ((startZeit + minute - restMinuten) / 60) % 24; 
        string uhrzeitString = stunden.ToString("D2") + ":" + restMinuten.ToString("D2");
        return uhrzeitString;
    }
}


