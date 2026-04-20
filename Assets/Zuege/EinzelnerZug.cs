using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EinzelnerZug
{
    [SerializeField]
    public int sekundenNachLetztemZug;
    [SerializeField]
    public string startNodeNamen ;
    [SerializeField]
    public string naechsterNodeNamen;
    [SerializeField]
    public string zielNodeNamen;
    [SerializeField]
    public int zeitProAbschnitt;
    [SerializeField]
    public string name;
    [SerializeField]
    public GameObject image;
}
