using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{

    public static string PATH = Application.persistentDataPath + "/save.json";

    private static bool isSaving = false;

    public static void Exists()
    {
        if (!File.Exists(PATH))
        {
            File.Create(PATH).Close();
        }
    }

    public static SaveData Load()
    {
        Debug.Log("LOAD 호출됨");
        if (!File.Exists(PATH))
        {
            Debug.Log("세이브 파일 없음, 새로 생성");
            return new SaveData();
        }

        string json = File.ReadAllText(PATH);

        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogError("JSON 파싱 실패");
            return new SaveData();
        }

        return data;
    }

    public static void Save(int stage, int score,int money, float times, bool[] parts,  int[] itemAmount, StoreItemList[] equippedPart)
    {
        SaveData data = new()
        {
            stage = stage,
            score = score,
            money = money,
            times = times,
            parts = parts,
            itemAmount = itemAmount,
            EquippedPart = equippedPart
        };
        File.WriteAllText(PATH, JsonUtility.ToJson(data));
    }

    public static void Save(SaveData data)
    {
        if (isSaving) return;

        isSaving = true;

        File.WriteAllText(PATH, JsonUtility.ToJson(data));

        isSaving = false;
    }

    public static void Init()
    {
        bool[] hasPart = { false, false, false, false, false, false, false, false };
        int[] itemAmount = { 0, 0, 0, 0, 0, 0, 0, 0 };
        StoreItemList[] equippedPart = { StoreItemList.None, StoreItemList.None, StoreItemList.None, StoreItemList.None, StoreItemList.None};
        Save(0, 0, 100, 0, hasPart, itemAmount, equippedPart);
    }

    [Serializable]
    public class SaveData
    {
        public float times;
        public int stage;
        public int score;
        public int money;
        public bool[] parts;
        public int[] itemAmount;
        public StoreItemList[] EquippedPart;
    }
}
