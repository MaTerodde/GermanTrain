using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class LevelEditorWindow : EditorWindow
{
    private LevelData data;
    private string connectingFromId;
    private Vector2 canvasOffset = new Vector2(50, 50);
    private float zoom = 1f;

    private static readonly Vector2 NodeSize = new Vector2(200, 130);
    private static readonly Color NodeColor = new Color(0.2f, 0.2f, 0.25f);
    private static readonly Color NodeHighlight = new Color(0.3f, 0.5f, 0.8f);

    [MenuItem("Weichengame/Level Editor")]
    public static void Open() => GetWindow<LevelEditorWindow>("Level Editor");

    // Convert a node's canvas-space position to screen-space rect
    Rect NodeScreenRect(LevelNodeData n) =>
        new Rect((n.editorPosition + canvasOffset) * zoom, NodeSize * zoom);

    // Port positions in screen space
    Vector2 FromPort(LevelNodeData n) =>
        (n.editorPosition + canvasOffset + new Vector2(NodeSize.x, NodeSize.y / 2)) * zoom;
    Vector2 ToPort(LevelNodeData n) =>
        (n.editorPosition + canvasOffset + new Vector2(0, NodeSize.y / 2)) * zoom;

    void OnGUI()
    {
        DrawToolbar();
        if (data == null)
        {
            EditorGUILayout.HelpBox("Select or create a Level asset above.", MessageType.Info);
            return;
        }

        Rect canvas = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        GUI.BeginClip(canvas);

        DrawBackground(canvas);

        Handles.BeginGUI();
        DrawConnections();
        Handles.EndGUI();

        BeginWindows();
        for (int i = 0; i < data.nodes.Count; i++)
        {
            LevelNodeData n = data.nodes[i];
            Rect nr = NodeScreenRect(n);
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = connectingFromId == n.id ? NodeHighlight : NodeColor;
            nr = GUI.Window(i, nr, NodeWindow, $"[{n.type}] {n.name}");
            GUI.backgroundColor = prev;
            // Convert screen rect back to canvas position
            Vector2 newPos = nr.position / zoom - canvasOffset;
            if (newPos != n.editorPosition)
            {
                n.editorPosition = newPos;
                EditorUtility.SetDirty(data);
            }
        }
        EndWindows();

        HandleCanvasEvents();
        GUI.EndClip();
    }

    void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        LevelData next = (LevelData)EditorGUILayout.ObjectField(data, typeof(LevelData), false, GUILayout.Width(220));
        if (next != data) { data = next; connectingFromId = null; Repaint(); }

        if (GUILayout.Button("New Level", EditorStyles.toolbarButton)) CreateLevel();
        if (GUILayout.Button("Import from Scene", EditorStyles.toolbarButton)) ImportFromScene();
        if (data != null && GUILayout.Button("Save", EditorStyles.toolbarButton))
        {
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
        }
        GUILayout.FlexibleSpace();
        if (connectingFromId != null)
            GUILayout.Label("Click target node  |  ESC to cancel", EditorStyles.toolbarButton);
        EditorGUILayout.EndHorizontal();
    }

    void NodeWindow(int id)
    {
        if (id >= data.nodes.Count) return;
        LevelNodeData n = data.nodes[id];

        EditorGUI.BeginChangeCheck();
        string newName = EditorGUILayout.TextField(n.name);
        if (EditorGUI.EndChangeCheck()) { n.name = newName; EditorUtility.SetDirty(data); }

        EditorGUILayout.LabelField("Eingänge", n.eingangIds.Count.ToString());
        EditorGUILayout.LabelField("Ausgänge", n.ausgangIds.Count.ToString());

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Connect →", GUILayout.Height(22)))
            connectingFromId = connectingFromId == n.id ? null : n.id;
        if (GUILayout.Button("✕", GUILayout.Width(24), GUILayout.Height(22)))
        {
            RemoveNode(n.id);
            GUIUtility.ExitGUI();
            return;
        }
        EditorGUILayout.EndHorizontal();

        GUI.DragWindow(new Rect(0, 0, NodeSize.x * zoom, 20 * zoom));
    }

    void DrawConnections()
    {
        float tanLen = 60f * zoom;

        foreach (var n in data.nodes)
        {
            Vector2 fp = FromPort(n);
            foreach (var toId in n.ausgangIds)
            {
                var target = data.nodes.Find(x => x.id == toId);
                if (target == null) continue;

                Vector2 tp = ToPort(target);
                Handles.DrawBezier(fp, tp,
                    fp + Vector2.right * tanLen,
                    tp - Vector2.right * tanLen,
                    Color.white, null, 2f);

                Vector2 mid = (fp + tp) / 2;
                Rect btnRect = new Rect(mid - new Vector2(8, 8), new Vector2(16, 16));
                Color prev = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.8f, 0.2f, 0.2f);
                if (GUI.Button(btnRect, "✕"))
                {
                    n.ausgangIds.Remove(toId);
                    target.eingangIds.Remove(n.id);
                    EditorUtility.SetDirty(data);
                    GUI.backgroundColor = prev;
                    GUIUtility.ExitGUI();
                    return;
                }
                GUI.backgroundColor = prev;
            }
        }

        if (connectingFromId != null)
        {
            var fromNode = data.nodes.Find(x => x.id == connectingFromId);
            if (fromNode != null)
            {
                Vector2 start = FromPort(fromNode);
                Vector2 mp = Event.current.mousePosition;
                Handles.DrawBezier(start, mp,
                    start + Vector2.right * tanLen, mp,
                    Color.yellow, null, 2f);
                Repaint();
            }
        }
    }

    void HandleCanvasEvents()
    {
        Event e = Event.current;

        if (e.type == EventType.ScrollWheel)
        {
            // Keep the world point under the mouse fixed while zooming
            Vector2 worldBefore = e.mousePosition / zoom - canvasOffset;
            zoom = Mathf.Clamp(zoom * (1f - e.delta.y * 0.05f), 0.1f, 4f);
            canvasOffset = e.mousePosition / zoom - worldBefore;
            Repaint();
            e.Use();
            return;
        }

        bool isPan = e.button == 2 || (e.button == 0 && e.alt);
        if (e.type == EventType.MouseDrag && isPan)
        {
            canvasOffset += e.delta / zoom;
            Repaint();
            e.Use();
            return;
        }

        if (e.type == EventType.MouseDown && e.button == 1)
        {
            ShowContextMenu(e.mousePosition);
            e.Use();
            return;
        }

        if (e.type == EventType.MouseDown && e.button == 0 && connectingFromId != null)
        {
            var target = data.nodes.Find(n => NodeScreenRect(n).Contains(e.mousePosition));

            if (target != null && target.id != connectingFromId)
            {
                var from = data.nodes.Find(n => n.id == connectingFromId);
                if (from != null && !from.ausgangIds.Contains(target.id))
                {
                    from.ausgangIds.Add(target.id);
                    if (!target.eingangIds.Contains(from.id))
                        target.eingangIds.Add(from.id);
                    EditorUtility.SetDirty(data);
                }
            }
            connectingFromId = null;
            e.Use();
        }

        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            connectingFromId = null;
            Repaint();
            e.Use();
        }
    }

    void ShowContextMenu(Vector2 screenPos)
    {
        Vector2 worldPos = screenPos / zoom - canvasOffset;
        var menu = new GenericMenu();
        menu.AddItem(new GUIContent("Add/Bahnhof"), false, () => AddNode(NodeType.Bahnhof, worldPos));
        menu.AddItem(new GUIContent("Add/Weiche"), false, () => AddNode(NodeType.Weiche, worldPos));
        menu.AddItem(new GUIContent("Add/Gerade"), false, () => AddNode(NodeType.Gerade, worldPos));
        menu.ShowAsContext();
    }

    void AddNode(NodeType type, Vector2 pos)
    {
        data.nodes.Add(new LevelNodeData
        {
            id = Guid.NewGuid().ToString(),
            name = type.ToString() + data.nodes.Count,
            type = type,
            editorPosition = pos
        });
        EditorUtility.SetDirty(data);
        Repaint();
    }

    void RemoveNode(string id)
    {
        data.nodes.RemoveAll(n => n.id == id);
        foreach (var n in data.nodes)
        {
            n.ausgangIds.Remove(id);
            n.eingangIds.Remove(id);
        }
        EditorUtility.SetDirty(data);
    }

    void ImportFromScene()
    {
        string path = EditorUtility.SaveFilePanelInProject("Import Level from Scene", "Level", "asset", "Save level asset");
        if (string.IsNullOrEmpty(path)) return;

        var asset = CreateInstance<LevelData>();
        const float scale = 250f;

        foreach (var r in FindObjectsOfType<Referencer>())
        {
            if (string.IsNullOrEmpty(r.refName)) continue;

            NodeType type;
            if (r.GetComponentInChildren<SwitchSwitcher>() != null)
                type = NodeType.Weiche;
            else if (r.GetComponentInChildren<TrackVisual>() != null)
                type = NodeType.Gerade;
            else
                type = NodeType.Bahnhof;

            Vector3 pos = r.transform.position;
            asset.nodes.Add(new LevelNodeData
            {
                id = Guid.NewGuid().ToString(),
                name = r.refName,
                type = type,
                editorPosition = new Vector2(pos.x * scale, -pos.y * scale)
            });
        }

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        data = asset;
        connectingFromId = null;
        Repaint();
    }

    void CreateLevel()
    {
        string path = EditorUtility.SaveFilePanelInProject("New Level", "NewLevel", "asset", "Save level asset");
        if (string.IsNullOrEmpty(path)) return;
        var asset = CreateInstance<LevelData>();
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        data = asset;
        connectingFromId = null;
    }

    void DrawBackground(Rect canvas)
    {
        EditorGUI.DrawRect(new Rect(0, 0, canvas.width, canvas.height), new Color(0.15f, 0.15f, 0.15f));
        Handles.BeginGUI();
        Handles.color = new Color(0.25f, 0.25f, 0.25f);
        float spacing = 40f * zoom;
        float ox = (canvasOffset.x * zoom) % spacing;
        float oy = (canvasOffset.y * zoom) % spacing;
        for (float x = ox; x < canvas.width; x += spacing)
            Handles.DrawLine(new Vector3(x, 0), new Vector3(x, canvas.height));
        for (float y = oy; y < canvas.height; y += spacing)
            Handles.DrawLine(new Vector3(0, y), new Vector3(canvas.width, y));
        Handles.color = Color.white;
        Handles.EndGUI();
    }
}
