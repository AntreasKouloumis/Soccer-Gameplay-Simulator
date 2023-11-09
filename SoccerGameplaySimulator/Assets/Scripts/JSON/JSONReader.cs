using System.Collections.Generic;
using System.IO;
using System.Linq;
using Data;
using UnityEngine;

public class JSONReader : MonoBehaviour
{
    private const string FilePath = "Assets/Resources/Data/Applicant-test.idf";
        
    [ContextMenu("ReadJSONFile")]
    private void ReadJSONFile()
    {
        if (File.Exists(FilePath))
        {
            string[] lines = File.ReadAllLines(FilePath);
            List<Frame> frames = lines.Select(t => JsonUtility.FromJson<Frame>(t)).ToList();
            
            Debug.LogError($"Data deserialized successfully! ({frames.Count} frames imported)");
        }
        else
        {
            Debug.LogError("Data not found!");
        }
    }
}