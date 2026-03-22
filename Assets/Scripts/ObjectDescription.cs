using UnityEngine;

public class ObjectDescription : MonoBehaviour //класс, описывающий объект сцены
{
    public string objectName; //имя объекта
    public ObjectTemplate template; //шаблон, по которому был создан объект
    public GameObject referenceButton; //ссылка на кнопку выбора объекта в сцене

    public void updateName(string newName) //метод обновления имени объекта
    {
        objectName = newName;
        referenceButton.GetComponent<ObjectButtonScript>().setText(newName);
        gameObject.name = newName;
    }

    public SaveData getData() // получение данных для сохранения
    {
        SaveData data = new SaveData(this);
        return data;
    }
}