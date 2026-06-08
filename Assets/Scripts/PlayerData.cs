using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[System.Serializable]
public class SerializableDictionary<TKey, TValue>
{
    public List<TKey> keys = new List<TKey>();
    public List<TValue> values = new List<TValue>();

    public void SetDictionary(Dictionary<TKey, TValue> dictionary)
    {
        keys.Clear();
        values.Clear();

        foreach (var pair in dictionary)
        {
            keys.Add(pair.Key);
            values.Add(pair.Value);
        }
    }

    public Dictionary<TKey, TValue> GetDictionary()
    {
        Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
        for (int i = 0; i < keys.Count; i++)
        {
            dictionary.Add(keys[i], values[i]);
        }
        return dictionary;
    }
}

[System.Serializable]
public class NestedSerializableDictionary<TKey, TInnerKey, TValue>
{
    public List<TKey> keys = new List<TKey>();
    public List<SerializableDictionary<TInnerKey, TValue>> values = new List<SerializableDictionary<TInnerKey, TValue>>();

    public void SetNestedDictionary(Dictionary<TKey, Dictionary<TInnerKey, TValue>> dictionary)
    {
        keys.Clear();
        values.Clear();
        foreach (var kvp in dictionary)
        {
            keys.Add(kvp.Key);

            // Serialize the inner dictionary
            SerializableDictionary<TInnerKey, TValue> innerSerializable = new SerializableDictionary<TInnerKey, TValue>();
            innerSerializable.SetDictionary(kvp.Value);
            values.Add(innerSerializable);
        }
    }

    public Dictionary<TKey, Dictionary<TInnerKey, TValue>> GetNestedDictionary()
    {
        Dictionary<TKey, Dictionary<TInnerKey, TValue>> dictionary = new Dictionary<TKey, Dictionary<TInnerKey, TValue>>();
        for (int i = 0; i < keys.Count; i++)
        {
            dictionary.Add(keys[i], values[i].GetDictionary());
        }
        return dictionary;
    }
}

public class PlayerData : MonoBehaviour
{
    public static PlayerData instance;
    public int currentLevel;
    public int upgradePoints;
    public int incomeBonus;
    public int energyCapBonus;
    public int energyRateBonus;

    // structure to store unit or attack upgrades, each with their own stats
    private Dictionary<string, Dictionary<string, float>> upgrades = new Dictionary<string, Dictionary<string, float>>();

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    // Upgrade a specific stat for a specific unit or attack
    public void UpgradeStat(string objName, string statName, float value)
    {
        // Ensure the dictionary exists
        if (!upgrades.ContainsKey(objName))
        {
            upgrades[objName] = new Dictionary<string, float>();
        }

        // Add or update the stat value
        if (!upgrades[objName].ContainsKey(statName))
        {
            upgrades[objName][statName] = 0f;
        }

        upgrades[objName][statName] += value;
    }

    // Get the value of a specific stat for a specific unit or attack
    public float GetStatUpgrade(string objName, string statName)
    {
        if (upgrades.ContainsKey(objName) && upgrades[objName].ContainsKey(statName))
        {
            return upgrades[objName][statName];
        }
        return 0f; // Default value if no upgrade exists
    }

    [System.Serializable]
    class SaveData
    {
        public int currentLevel;
        public int upgradePoints;
        public int incomeBonus;
        public int energyCapBonus;
        public int energyRateBonus;
        public NestedSerializableDictionary<string, string, float> upgrades =
            new NestedSerializableDictionary<string, string, float>();
    }

    public void Save()
    {
        SaveData data = new SaveData();
        data.currentLevel = currentLevel;
        data.upgradePoints = upgradePoints;
        data.incomeBonus = incomeBonus;
        data.energyCapBonus = energyCapBonus;
        data.energyRateBonus = energyRateBonus;
        data.upgrades.SetNestedDictionary(upgrades);
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void Load()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            currentLevel = data.currentLevel;
            upgradePoints = data.upgradePoints;
            incomeBonus = data.incomeBonus;
            energyCapBonus = data.energyCapBonus;
            energyRateBonus = data.energyRateBonus;
            upgrades = data.upgrades.GetNestedDictionary();
        }
    }

    public void Clear()
    {
        currentLevel = 1;
        upgradePoints = 0;
        incomeBonus = 0;
        energyCapBonus = 0;
        energyRateBonus = 0;
        upgrades = new Dictionary<string, Dictionary<string, float>>();
    }
}
