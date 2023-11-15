using System.IO;
using System.Linq;
using Data;
using UnityEngine;

/// <summary>
/// JSON format file reader.
/// </summary>
public class JSONReader
{
    /// <summary>
    /// Reads a sequence of frames of data from a JSON format file.
    /// </summary>
    /// <param name="filePath">Path of the file from which to read the JSON.</param>
    /// <returns>Sequence of frames of data.</returns>
    public static Sequence ReadSequenceJSONFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("Data not found!");
            return null;
        }

        string[] lines = File.ReadAllLines(filePath);
        Sequence sequence = new Sequence(lines.Select(JsonUtility.FromJson<Frame>));

        Debug.Log($"Data deserialized successfully! ({sequence.Count} frames imported)");
        return sequence;
    }
}