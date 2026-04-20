using System;
using System.Collections.Generic;
using UnityEngine;

public enum NodeType { Bahnhof, Weiche, Gerade }

[Serializable]
public class LevelNodeData
{
    public string id;
    public string name;
    public NodeType type;
    public Vector2 editorPosition;
    public List<string> eingangIds = new List<string>();
    public List<string> ausgangIds = new List<string>();
}

[CreateAssetMenu(fileName = "NewLevel", menuName = "Weichengame/Level")]
public class LevelData : ScriptableObject
{
    public List<LevelNodeData> nodes = new List<LevelNodeData>();
}
