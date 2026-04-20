using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Sprueche", menuName = "Scriptable Objects/Sprueche")]
public class Sprueche : ScriptableObject
{
    [SerializeField]
    public List<string> sprueche;
}
