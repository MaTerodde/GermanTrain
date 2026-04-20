using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using TMPro;

public class Zug : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public InputAction actions;

    public GameObject explosion;
    public GameObject zeitUI;

    private Node letzteNode;
    public Node aktuelleNode;
    public Node naechsteNode;
    public Node ziel;
    public Node start;
    public string zugName;

    public GameObject visualPrefab;
    private GameObject visualReference;

    public int startZeit;
    public int zeitProAbschnitt;
    public int abschnitteDurchfahren = 0;
    public float minZeit;

    private int zeitImAktuellenAbschnitt = 0;
    public bool drehen = false;

    public void SetzeReise(Node aktuelleNode, Node naechsteNode, Node ziel, int zeitProAbschnitt,string name)
    {
        zeitUI = GameObject.Find("ZeitAnzeige");

        zugName = name;
        start = aktuelleNode;
        this.aktuelleNode = aktuelleNode;
        this.naechsteNode = naechsteNode;
        this.ziel = ziel;
        this.zeitProAbschnitt = zeitProAbschnitt;

        // Visual
        visualReference = Instantiate(visualPrefab, this.transform);
        visualReference.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = zugName;
        visualReference.transform.GetChild(1).GetComponent<TrainFlipper>().trainRef = this.gameObject;
        visualReference.SetActive(false);
        //visualReference.GetComponent<TrainVisual>().MoveTo(aktuelleNode.name);


        //Reward kalkulieren
        minZeit = BerechneSchritte(aktuelleNode, naechsteNode, ziel);
        Debug.Log("MinZeit: " + minZeit);
        if (ziel==aktuelleNode)
        {
           throw new Exception("Ziel ist gleich start Node");
        }
    }


    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Drehen!");
            drehen = true;
        }
    }


    void FixedUpdate()
    {
        zeitImAktuellenAbschnitt++;
        if(zeitImAktuellenAbschnitt < zeitProAbschnitt)
        {
            Debug.Log("Ich bin in " + aktuelleNode.name + " und fahre nach " + naechsteNode.name + " (" + zeitImAktuellenAbschnitt + "/" + zeitProAbschnitt + ")");
            return;
        }
        visualReference.SetActive(true);
        visualReference.GetComponent<TrainVisual>().MoveTo(aktuelleNode.name, naechsteNode.name);
        zeitImAktuellenAbschnitt = 0;
        Debug.Log("Ich war in " + aktuelleNode.name);

        Debug.Log(aktuelleNode.name + " -> " + naechsteNode.name);
        if(naechsteNode.istBesetzt)
        {
            aktuelleNode.besetzenderZug = null;
            aktuelleNode.istBesetzt = false;
            if (naechsteNode.besetzenderZug != null)
            {
                naechsteNode.besetzenderZug.GetComponent<Zug>().EndeDesZuges(true);
                naechsteNode.besetzenderZug = null;
            }
            naechsteNode.istBesetzt = false;
            EndeDesZuges(true);
            return;
        }

        naechsteNode.besetzenderZug = this.gameObject;
        aktuelleNode.besetzenderZug = null;
        naechsteNode.istBesetzt = true;
        aktuelleNode.istBesetzt = false;

        letzteNode = aktuelleNode;
        aktuelleNode = naechsteNode;
        naechsteNode = aktuelleNode.FindeNaechstenNode(letzteNode);

        if (drehen)
        {
            Drehen();
            drehen = false;
        }

        if (letzteNode == ziel && !drehen)
        {
            aktuelleNode.istBesetzt = false;
            aktuelleNode.besetzenderZug = null;
            EndeDesZuges(false);
        }
        abschnitteDurchfahren++;
    }

    public void EndeDesZuges(bool istExplodiert)
    {
        GameObject.Find("ZugErsteller").GetComponent<ZugErsteller>().ZugEndeMelden(istExplodiert, (int)minZeit, abschnitteDurchfahren);
        if (istExplodiert)
        {
            StartCoroutine(Destroy());
        }
        else
        {
            Debug.Log("Angekommen in " + abschnitteDurchfahren + " // MinDist: " + minZeit);
            AudioSource audio = GameObject.Find("Audio_Erreicht").GetComponent<AudioSource>();
            audio.Play();
            zeitUI.GetComponent<ZeitAnzeige>().ZugGeschafft();
            Destroy(gameObject, Time.fixedDeltaTime / 2);
        }
    }

    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(Time.fixedDeltaTime / 1.2f);
        Instantiate(explosion, visualReference.transform.position + new Vector3(0, -0.2f, 0.1f), Quaternion.identity);
        yield return new WaitForEndOfFrame();
        Destroy(gameObject);
        yield return null;
    }

    private int BerechneSchritte(Node start, Node naechsteNode, Node ziel)
    {
        HashSet<Node> visited = new HashSet<Node>();
        Queue<(Node node, int steps)> queue = new Queue<(Node node, int steps)>();
        Queue<(Node node, int steps)> vorgaengerQueue = new Queue<(Node node, int steps)>();

        if(start == ziel)
            return 0;

        queue.Enqueue((naechsteNode, 0));
        vorgaengerQueue.Enqueue((start, 0));

        while (queue.Count > 0)
        {
            var (current, steps) = queue.Dequeue();
            var (vorgaenger, stepsVor) = vorgaengerQueue.Dequeue();

            if (visited.Contains(current))
                continue;

            visited.Add(current);

            if (current == ziel)
                return steps;

            var nachbarn = current.FindeAlleNodes(vorgaenger);


            if (nachbarn == null)
                continue;

            foreach (var n in nachbarn)
            {
                if (!visited.Contains(n))
                    queue.Enqueue((n, steps + 1));
                    vorgaengerQueue.Enqueue((current, stepsVor + 1));
            }
        }

        return UnityEngine.Random.Range(10,20); // kein Pfad gefunden
    }


    private void Drehen()
    {
        Node letztNodeZW = letzteNode;
        letzteNode = naechsteNode;
        naechsteNode = letztNodeZW;
    }

}
