using UnityEngine;
using UnityEngine.UI;

public class AddCommand : ICommand //команда на добавление объекта в сцену
{
    UIBuilder builder; //ссылка на скрипт, отвечающий за построение UI
    ObjectTemplate template; //шаблон объекта, который необходимо добавить
    GameObject newObject; //ссылка на добавленный объект

    Vector3 spawnPosition;
    bool isCreated = false;

    public AddCommand(UIBuilder builder, ObjectTemplate template) //конструктор класса
    {
        this.builder = builder;
        this.template = template;

        this.spawnPosition = new Vector3(Random.Range(-15, 15), 0, Random.Range(-15, 15));
    }

    public void Execute() //реализация метода выполнения команды
    {
        if (!isCreated) // Если выполняем в ПЕРВЫЙ раз - создаем объект
        {
            newObject = GameObject.Instantiate(template.objectPrefab); // создание нового объекта
            //добавление новому объекту скрипта, содержащего его описание
            ObjectDescription objectDescr = newObject.AddComponent<ObjectDescription>();

            newObject.transform.position = spawnPosition;

            //создание кнопки, которая будет ссылаться на новый объект
            GameObject button = GameObject.Instantiate(builder.objectReferenceButtonPrefab, builder.referenceButtonsContainer);
            button.GetComponent<ObjectButtonScript>().setText(newObject.name);

            button.GetComponent<Button>().onClick.AddListener(delegate { builder.cursor.select(newObject); });

            objectDescr.objectName = newObject.name;
            objectDescr.template = template;
            objectDescr.referenceButton = button;

            builder.addObject(objectDescr); //добавление объекта в список
            isCreated = true;
        }

        else
        {
            if (newObject != null)
            {
                newObject.SetActive(true);
                newObject.GetComponent<ObjectDescription>().referenceButton.SetActive(true);
            }
        }
    }

    public void Undo() //pеализация метода отмены команды
    {
        builder.cursor.deselect(); //сброс выделения с объекта

        ////получение ссылки на кнопку связанную с объектом
        //Transform button = newObject.GetComponent<ObjectDescription>().referenceButton.transform;

        ////удаление связанной с объектом кнопки из списка
        //for (int i = 0; i < builder.referenceButtonsContainer.childCount; i++)
        //{
        //    Transform child = builder.referenceButtonsContainer.GetChild(i);
        //    if (child == button)
        //    {
        //        GameObject.Destroy(child.gameObject);
        //        break;
        //    }
        //}
        //GameObject.Destroy(newObject); //удаление объекта

        if (newObject != null)
        {
            newObject.SetActive(false);
            newObject.GetComponent<ObjectDescription>().referenceButton.SetActive(false);
        }
    }
}