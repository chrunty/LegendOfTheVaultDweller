using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Godot;

public class ScoreEntry
{
    public int Deaths { get; set; }
    public double TimeSeconds { get; set; }
}

[GlobalClass]
public partial class SaveManager : Node
{
	static readonly string FilePath = ProjectSettings.GlobalizePath("res://scoreboard.json");
	static readonly JsonSerializerOptions options = new() { WriteIndented = true };


	public static void Save(List<ScoreEntry> scores) => File.WriteAllText(FilePath, JsonSerializer.Serialize(scores, options));

	public static List<ScoreEntry> Load()
	{
		if (!File.Exists(FilePath))
			return [];
		
		return JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(FilePath)) ?? [];
	}
}
