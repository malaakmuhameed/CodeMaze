using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class CodeMazeDoorAudit
{
    [MenuItem("CodeMaze/Write Door Audit")]
    public static void Run()
    {
        var report = new StringBuilder();
        foreach (var path in new[] { "Assets/Level1.unity", "Assets/Level 2.unity", "Assets/Level 3.unity" })
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject).ToArray();
            var map = all.Select(g => g.GetComponent<Tilemap>()).First(m => m != null && m.name == "wall");
            report.AppendLine(path);
            report.AppendLine("wall bounds " + map.cellBounds);
            foreach (var d in all.Where(g => g.name.StartsWith("door", System.StringComparison.OrdinalIgnoreCase)))
            {
                var sprite = d.GetComponent<SpriteRenderer>();
                var boxes = d.GetComponents<BoxCollider2D>();
                var body = d.GetComponent<Rigidbody2D>();
                var image = sprite == null ? null : sprite.sprite;
                report.AppendLine($"door {d.name} pos={d.transform.position} scale={d.transform.lossyScale} cell={map.WorldToCell(d.transform.position)} sprite={(image == null ? "none" : image.name)} spritePath={AssetDatabase.GetAssetPath(image)} sorting={(sprite == null ? 0 : sprite.sortingOrder)} boxes={string.Join(";", boxes.Select(c => $"{c.size}/{c.offset}/trigger={c.isTrigger}"))} rb={(body == null ? "none" : body.bodyType.ToString())} controller={d.GetComponent<DoorController>() != null}");
            }
            var player = all.First(g => g.GetComponent<playerMovement>() != null);
            var flag = all.First(g => g.GetComponent<ExitFlag>() != null);
            report.AppendLine($"player={player.transform.position} flag={flag.transform.position}");
            var panel = all.FirstOrDefault(g => g.name == "questionpanel");
            report.AppendLine($"questionpanel={(panel == null ? "missing" : panel.GetComponent<RectTransform>().sizeDelta + " scale=" + panel.transform.localScale)} questionManager={all.Count(g => g.GetComponent<QuestionManager>() != null)}");
            var bounds = map.cellBounds;
            for (int y = bounds.yMax - 1; y >= bounds.yMin; y--)
            {
                var line = new StringBuilder();
                for (int x = bounds.xMin; x < bounds.xMax; x++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    var symbol = map.HasTile(cell) ? '#' : '.';
                    if (map.WorldToCell(player.transform.position) == cell) symbol = 'P';
                    if (map.WorldToCell(flag.transform.position) == cell) symbol = 'F';
                    foreach (var door in all.Where(g => g.name.StartsWith("door", System.StringComparison.OrdinalIgnoreCase)))
                        if (map.WorldToCell(door.transform.position) == cell) symbol = 'D';
                    line.Append(symbol);
                }
                report.AppendLine($"{y,3} {line}");
            }
            report.AppendLine();
        }
        Directory.CreateDirectory("Temp");
        File.WriteAllText("Temp/CodeMazeDoorAudit.txt", report.ToString());
        EditorSceneManager.OpenScene("Assets/Level1.unity", OpenSceneMode.Single);
        Debug.Log("Door audit written to Temp/CodeMazeDoorAudit.txt");
    }
}
