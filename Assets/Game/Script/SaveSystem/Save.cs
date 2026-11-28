using System.IO;
using UnityEngine;

public static class Save
{
    private static string SavePath =>
       Path.Combine(Application.persistentDataPath, "SaveData.json");

    public static void SaveGame(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(SavePath, json);
    }

    public static SaveData LoadGame()
    {
        if (!File.Exists(SavePath))
            return CreateDefaultData();

        string json = File.ReadAllText(SavePath);

        return JsonUtility.FromJson<SaveData>(json);
    }

    public static SaveData CreateDefaultData()
    {
        return new SaveData
        {
            RockAmount = 0,
            OreAmount = 0,
            PurchasedPick = new bool[4],
            PurchasedPickCount = 0,
        };
    }
}