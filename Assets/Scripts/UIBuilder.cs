using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class UIBuilder : MonoBehaviour //скрипт, отвечающий за построение UI
{
    [SerializeField] GameObject objectButtonPrefab; //ссылка на шаблон кнопки добавления объекта
    [SerializeField] Transform buttonsContainer; //ссылка на элемент интерфейса, в который будут добавляться кнопки
    ObjectTemplate[] objectTemplates;

    [SerializeField] public GameObject objectReferenceButtonPrefab; //ссылка на шаблон кнопки выбора объекта

    [SerializeField]
    public Transform referenceButtonsContainer; //ссылка на элемент интерфейса, в который будут добавляться кнопки

    [SerializeField] public Cursor cursor;

    List<ObjectDescription> objectsList = new List<ObjectDescription>(); //список объектов в сцене

    void Start()
    {
        objectTemplates = Resources.LoadAll<ObjectTemplate>("Objects");

        foreach (ObjectTemplate template in objectTemplates)
        {
            GameObject button = Instantiate(objectButtonPrefab, buttonsContainer);

            button.GetComponent<ObjectButtonScript>().setText(template.objectType);
            button.GetComponent<ObjectButtonScript>().setSprite(template.objectIcon);

            button.GetComponent<Button>().onClick.AddListener(delegate { createObject(template); });
        }
    }

    //public void createObject(ObjectTemplate template) //метод добавления объекта в сцену
    //{
    //    GameObject newObject = Instantiate(template.objectPrefab); //создание нового объекта
    //    ObjectDescription objectDescr = newObject.AddComponent<ObjectDescription>();
    //    newObject.transform.position = new Vector3(Random.Range(-15, 15), 0, Random.Range(-15, 15));

    //    GameObject button = Instantiate(objectReferenceButtonPrefab, referenceButtonsContainer);
    //    button.GetComponent<ObjectButtonScript>().setText(newObject.name);
    //    button.GetComponent<Button>().onClick.AddListener(delegate { cursor.select(newObject); });

    //    objectDescr.objectName = newObject.name;
    //    objectDescr.template = template;
    //    objectDescr.referenceButton = button;
    //}

    public void createObject(ObjectTemplate template) //метод добавления объекта в сцену
    {
        ICommand command = new AddCommand(this, template); //создание команды на добавление объекта
        CommandInvoker.ExeqteCommand(command); //исполнение команды на добавление объекта
    }

    public void addObject(ObjectDescription objectDescription) //добавление объекта в список
    {
        objectsList.Add(objectDescription);
    }

    public void Undo()
    {
        CommandInvoker.undoCommand(); //отмена команды
        cursor.updatePanel();
    }

    public void Redo()
    {
        CommandInvoker.redoCommand(); //повтор команды
        cursor.updatePanel();
    }

    List<SaveData> getSaveData() //получение списка данных для сохранения
    {
        List<SaveData> saveList = new List<SaveData>();
        foreach (ObjectDescription item in objectsList)
            if (item.gameObject.activeSelf)
                saveList.Add(item.getData());
        return saveList;
    }

    ObjectTemplate findTemblateByType(string type) //поиск шаблона по типу
    {
        foreach (ObjectTemplate template in objectTemplates)
            if (template.objectType == type)
                return template;
        return null;
    }

    public void sceneClear() //очистка сцены
    {
        foreach (ObjectDescription descr in objectsList)
        {
            if (descr != null)
            {
                if (descr.referenceButton != null)
                    Destroy(descr.referenceButton);

                if (descr.gameObject != null)
                    Destroy(descr.gameObject);
            }
        }
        objectsList.Clear();

        CommandInvoker.ClearStack();
    }

    public void loadFromFile() //загрузка данных из файла
    {
        string fileName = EditorUtility.OpenFilePanel("Load scene from json", "", "json");
        List<SaveData> savelist = SaveLoadSystem.LoadFromFile(fileName);
        sceneClear();
        foreach (SaveData data in savelist)
        {
            ObjectTemplate template = findTemblateByType(data.objectType);
            if (template == null) continue;
            ICommand command = new LoadCommand(this, template, data);
            CommandInvoker.ExeqteCommand(command);
        }
        CommandInvoker.ClearStack(); //очистка стека отмены команд
    }

    public void saveToFile() //сохранение данных в файл
    {
        string fileName = EditorUtility.SaveFilePanel("Save scene as json", "", "scene" + ".json", "json");
        SaveLoadSystem.SaveToFile(fileName, getSaveData());
    }
}