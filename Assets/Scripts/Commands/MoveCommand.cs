using UnityEngine;

public class MoveCommand : ICommand //команда на перемещение объекта
{
    GameObject selectedObject; //ссылка на выбранный объект
    Vector3 oldPosition; //исходная позиция объекта
    Vector3 newPosition; //конечная позиция объекта

    public MoveCommand(GameObject selectedObject, Vector3 oldPosition, Vector3 newPosition)
    {
        this.selectedObject = selectedObject;
        this.oldPosition = oldPosition;
        this.newPosition = newPosition;
    }

    public void Execute()
    {
        if (selectedObject != null)
            selectedObject.transform.position = newPosition;
    }

    public void Undo()
    {
        if (selectedObject != null)
            selectedObject.transform.position = oldPosition;
    }
}