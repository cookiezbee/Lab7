using UnityEngine;
using UnityEngine.UI;

public class LoadCommand : ICommand //команда на добавление загруженного из файла объекта
{
    UIBuilder builder; //ссылка на скрипт, отвечающий за построение UI
    ObjectTemplate template; //шаблон объекта, который необходимо добавить
    GameObject newObject; //ссылка на добавленный объект
    SaveData saveData; //ссылка на сохранённые данные

    public LoadCommand(UIBuilder builder, ObjectTemplate template, SaveData saveData) //конструктор класса
    {
        this.builder = builder;
        this.template = template;
        this.saveData = saveData;
    }

    public void Execute() //реализация метода выполнения команды
    {
        newObject = GameObject.Instantiate(template.objectPrefab); //создание нового объекта
        //добавление новому объекту скрипта, содержащего его описание
        ObjectDescription objectDescr = newObject.AddComponent<ObjectDescription>();
        saveData.getDescription(objectDescr); // получение сохранённых данных

        //создание кнопки, которая будет ссылаться на новый объект
        GameObject button = GameObject.Instantiate(builder.objectReferenceButtonPrefab, builder.referenceButtonsContainer);
        newObject.name = objectDescr.objectName;
        button.GetComponent<ObjectButtonScript>().setText(objectDescr.objectName);
        button.GetComponent<Button>().onClick.AddListener(delegate { builder.cursor.select(newObject); });

        objectDescr.template = template;
        objectDescr.referenceButton = button;
        builder.addObject(objectDescr); //добавление объекта в список
    }

    public void Undo() //peализация метода отмены команды
    {
    }
}