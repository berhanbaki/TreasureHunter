using System;
using System.Text.Json;
using System.IO;
using TreasureHunter.Models;
namespace TreasureHunter.Game
{

	public class SaveManager
	{
        public void SaveGame(SaveData saveData)
        {
            string json = JsonSerializer.Serialize(saveData);
            string folderPath = "Saves";
            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "savegame.json");

            File.WriteAllText(filePath, json);
        }
        public SaveData? LoadGame()
        {
            string folderPath = "Saves";
            string filePath = Path.Combine(folderPath, "savegame.json");

            if (!File.Exists(filePath))
            {
                return null;
            }

            string json = File.ReadAllText(filePath);

            SaveData? saveData = JsonSerializer.Deserialize<SaveData>(json);

            return saveData;
        }
    }
}