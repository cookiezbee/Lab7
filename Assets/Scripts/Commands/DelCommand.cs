using UnityEngine;

public class DelCommand : ICommand //команда на удаление объекта из сцены
{
    GameObject selectedObject; //ссылка на выбранный объект

    public DelCommand(GameObject selectedObject)
    {
        this.selectedObject = selectedObject;
    }

    public void Execute()
    {
        if (selectedObject == null) return;
        //сокрытие объекта в сцене и ассоциированной с ним кнопки в списке
        selectedObject.SetActive(false);
        selectedObject.GetComponent<ObjectDescription>().referenceButton.SetActive(false);
    }

    public void Undo()
    {
        if (selectedObject == null) return;
        selectedObject.SetActive(true);
        selectedObject.GetComponent<ObjectDescription>().referenceButton.SetActive(true);
    }
}