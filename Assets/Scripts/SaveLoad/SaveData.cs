using UnityEngine;

[System.Serializable]
public class SaveData //класс, описывающий сохраняемые данные
{
    public string objectName; //имя объекта
    public string objectType; //тип объекта
    public Vector3 position; //позиция объекта
    public Quaternion rotation;

    public SaveData(ObjectDescription od) //получение данных для сохранения из описания объекта сцены
    {
        objectType = od.template.objectType;
        objectName = od.objectName;
        position = od.transform.position;
        rotation = od.transform.rotation;
    }

    public void getDescription(ObjectDescription od) //заполнение объекта сцены данными
    {
        od.objectName = objectName;
        od.transform.position = position;
        od.transform.rotation = rotation;
    }
}