using UnityEngine;

public class RotateCommand : ICommand //команда на вращение объекта
{
    GameObject selectedObject; //ссылка на выбранный объект
    Quaternion oldRotation; //исходный поворот
    Quaternion newRotation; //новый поворот

    public RotateCommand(GameObject selectedObject, Quaternion oldRotation, Quaternion newRotation)
    {
        this.selectedObject = selectedObject;
        this.oldRotation = oldRotation;
        this.newRotation = newRotation;
    }

    public void Execute()
    {
        if (selectedObject != null)
            selectedObject.transform.rotation = newRotation;
    }

    public void Undo()
    {
        if (selectedObject != null)
            selectedObject.transform.rotation = oldRotation;
    }
}