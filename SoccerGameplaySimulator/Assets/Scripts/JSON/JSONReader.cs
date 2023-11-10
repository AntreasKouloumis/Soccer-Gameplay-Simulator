using System.IO;
using System.Linq;
using Data;
using UnityEngine;

public class JSONReader
{
    public static Sequence ReadSequenceJSONFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("Data not found!");
            return null;
        }

        string[] lines = File.ReadAllLines(filePath);
        Sequence sequence = new Sequence(lines.Select(JsonUtility.FromJson<Frame>));

        Debug.Log($"Data deserialized successfully! ({sequence.FrameCount} frames imported)");
        return sequence;
    }
}