public class RenameCommand : ICommand //команда на переименование объекта
{
    ObjectDescription selectedObject; //ссылка на выбранный объект
    public string oldName; //старое имя
    public string newName; //новое имя

    public RenameCommand(ObjectDescription selectedObject, string oldName, string newName)
    {
        this.selectedObject = selectedObject;
        this.oldName = oldName;
        this.newName = newName;
    }

    public void Execute()
    {
        if (selectedObject != null) selectedObject.updateName(newName);
    }

    public void Undo()
    {
        if (selectedObject != null) selectedObject.updateName(oldName);
    }
}