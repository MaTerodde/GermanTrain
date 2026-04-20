using System.Collections.Generic;
using UnityEngine;

public abstract class Node
{
    public List<Node> ausgaenge = new List<Node>();
    public List<Node> eingaenge = new List<Node>();
    public int aktiverAnschluss=0;
    public string name;
    public int kaputt = 0;
    public bool istBesetzt = false;
    public GameObject besetzenderZug;


    public abstract Node FindeNaechstenNode(Node letzteNode);

    public abstract List<Node> FindeAlleNodes(Node von);
   
        //if (eingaenge.Count == 0)
        //{
        //    List<Node> weiterfahren = new List<Node>();
        //    foreach (var a in ausgaenge)        {
        //        if (a != von)             weiterfahren.Add(a);
        //    }
        
        //    return weiterfahren;
        //}
        //Node eingang = eingaenge[0];
        //if (von == eingang)
        //{
        //    List<Node> ausgaenge = new List<Node>();
        //    ausgaenge.AddRange(this.ausgaenge);
        //    return ausgaenge;
        //}
        //else if (ausgaenge.Contains(von))
        //{
        //    List<Node> schmeingang = new List<Node>();
        //    schmeingang.Add(this.eingaenge[0]);
        //    return schmeingang;
        //}
        //else if (eingang == ausgaenge[aktiverAnschluss])
        //{
        //    List<Node> schmeingang = new List<Node>();
        //    schmeingang.Add(this.eingaenge[0]);
        //    return schmeingang;
        //}
        //else
        //{
        //    Debug.Log("Ung�ltiger Anschluss: " + von.name + " bei Node: " + name);
        //    Assert.Fail("Ung�ltiger Anschluss");
        //    return null;
        //}

    public void SetzeEingang(Node _eingang)
    {
        eingaenge.Add(_eingang);
    }

    public void SetzeAusgang(Node _ausgang)
    {
        ausgaenge.Add(_ausgang);
    }  
}
