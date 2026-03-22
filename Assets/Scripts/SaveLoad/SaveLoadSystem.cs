using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class DataList //список данных для сохранения
{
    public List<SaveData> list;
}

public class SaveLoadSystem //система сохранения/загрузки данных
{
    public static void SaveToFile(string fileName, List<SaveData> saveData) //метод сохранения в файл
    {
        DataList saveList = new DataList();
        saveList.list = saveData;
        string json = JsonUtility.ToJson(saveList); //преобразование саписка в json строку
        File.WriteAllText(fileName, json);
    }

    public static List<SaveData> LoadFromFile(string fileName) //метод загрузки из файла
    {
        string json = File.ReadAllText(fileName);
        DataList loadList = JsonUtility.FromJson<DataList>(json); //преобразование json строки в список
        return loadList.list;
    }
}