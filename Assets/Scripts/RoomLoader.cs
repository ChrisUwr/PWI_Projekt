using System.Diagnostics;
using System.IO;
using UnityEngine;

public class RoomLoader : MonoBehaviour
{
    public TextAsset layoutJson;
    public GameObject startPrefab;
    public GameObject[] prefaby;

    [System.Serializable]
    private class Pokoj { public int index; public float x, y; }

    [System.Serializable]
    private class Uklad { public Pokoj[] rooms; }

    void Start()
    {
        string projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        string generatorDir = Path.Combine(projectRoot, "Assets", "Generator");
        string scriptPath = Path.Combine(generatorDir, "RoomGenerator.py");
        string layoutPath = Path.Combine(generatorDir, "layout.json");

        string pythonExe = File.Exists("/usr/local/bin/python3")
            ? "/usr/local/bin/python3"
            : "python3";

        var psi = new ProcessStartInfo
        {
            FileName = pythonExe,
            Arguments = $"\"{scriptPath}\"",
            WorkingDirectory = generatorDir,
            UseShellExecute = false,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi);
        if (process == null)
        {
            UnityEngine.Debug.LogError("Nie udało się uruchomić Pythona.");
            return;
        }

        string err = process.StandardError.ReadToEnd();
        process.WaitForExit();
        UnityEngine.Debug.Log($"Python exit code: {process.ExitCode}");

        if (process.ExitCode != 0)
            UnityEngine.Debug.LogError("Błąd RoomGenerator.py: " + err);

        string json = File.Exists(layoutPath) ? File.ReadAllText(layoutPath) : layoutJson.text;
        Uklad uklad = JsonUtility.FromJson<Uklad>(json);
        UnityEngine.Debug.Log("Pokoi do utworzenia: " + uklad.rooms.Length);

        foreach (Pokoj p in uklad.rooms)
        {
            GameObject prefab = p.index < 0 ? startPrefab : prefaby[p.index];
            GameObject pokoj = Instantiate(prefab, new Vector3(p.x, p.y, 0), Quaternion.identity);
            pokoj.SetActive(true);
        }
    }
}