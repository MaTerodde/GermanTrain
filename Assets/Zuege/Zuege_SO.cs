using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Zuege_SO", menuName = "Scriptable Objects/Zuege_SO")]
public class Zuege_SO : ScriptableObject
{
    [SerializeField]
    public List<EinzelnerZug> zuege = new ();
}
