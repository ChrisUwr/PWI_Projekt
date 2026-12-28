
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static RoomObjects;

[CustomEditor(typeof(RoomExporter))]
public class RoomExporterEditor : Editor
{
    private const string DOOR_NODES = "DoorNodes";

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RoomExporter exporter = (RoomExporter)target;

        GUILayout.Space(15);

        GUI.backgroundColor = new Color(0.3f, 0.8f, 0.5f);

        if(GUILayout.Button("Generate Room Data", GUILayout.Height(40)))
        {
            Generate(exporter);
        }

        GUI.backgroundColor = Color.white;
    }

    private void Generate(RoomExporter exporter)
    {
        List<Room> rooms = new List<Room>();

        foreach(Transform roomObject in exporter.transform)
        {
            if(roomObject == exporter.transform)
                continue;

            Tilemap tilemap = roomObject.GetComponentInChildren<Tilemap>(true);

            if(tilemap == null)
            {
                Debug.LogError("Tilemap not found in " + roomObject.name);
                return;
            }

            BoundsInt bounds = tilemap.cellBounds;

            int width = bounds.size.x;
            int height = bounds.size.y;

            List<Door> doors = new List<Door>();

            Transform doorNodes = roomObject.Find(DOOR_NODES);

            if(doorNodes == null)
            {
                Debug.LogError("DoorNodes not found in object " + roomObject.name);
                return;
            }

            for(int i = 0; i < doorNodes.childCount; i++)
            {
                Transform child = doorNodes.GetChild(i);

                Door door = new Door
                {
                    position = child.position,
                    direction = new Vector2(Mathf.Round(child.up.x), Mathf.Round(child.up.y))
                };

                doors.Add(door);
            }

            Room room = new Room
            {
                width = width,
                height = height,
                doors = doors.ToArray()
            };

            rooms.Add(room);
        }

        RoomGenerationInputData inputData = new RoomGenerationInputData
        {
            rooms = rooms.ToArray()
        };

        string json = JsonUtility.ToJson(inputData, true);

        string path = EditorUtility.SaveFilePanel(
            "Save Room Data",
            Application.dataPath,
            "RoomData",
            "json"
        );

        if(!string.IsNullOrEmpty(path))
        {
            File.WriteAllText(path, json);
            AssetDatabase.Refresh();
            Debug.Log("Room data generated successfully!");
        }
    }
}
