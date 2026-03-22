using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectPanelScript : MonoBehaviour //скрипт панели редактирования выбранного объекта
{
    [SerializeField] TMP_InputField objectName; //поле для редактирования имени объекта
    [SerializeField] Button updateNameButton; //кнопка обновления имени
    [SerializeField] Slider rotationSlider; //слайдер поворота объекта
    [SerializeField] TMP_Text rotationText; //текст угла поворота

    ObjectDescription selectedObject; //ссылка на выбранный объект

    Quaternion startRotation;

    void setEditingState(bool state) //включение/выключение элементов редактирования
    {
        objectName.interactable = state;
        updateNameButton.interactable = state;
        rotationSlider.interactable = state;
    }

    public void setObject(ObjectDescription od) //метод установки выбранного объекта
    {
        selectedObject = od;

        objectName.text = selectedObject.objectName;

        float yRotation = selectedObject.transform.eulerAngles.y;
        rotationSlider.value = yRotation;

        if (rotationText != null)
            rotationText.text = "Поворот: " + Mathf.RoundToInt(yRotation);

        setEditingState(true);
    }

    public void clearPanel() //метод очистки информации на панели
    {
        objectName.text = "";
        selectedObject = null;

        rotationSlider.value = 0;

        if (rotationText != null)
            rotationText.text = "Поворот: 0";

        setEditingState(false);
    }

    public void updateName() //метод обновления имени выбранного объекта
    {
        if (selectedObject != null)
        {
            ICommand command = new RenameCommand(selectedObject, selectedObject.objectName, objectName.text);
            CommandInvoker.ExeqteCommand(command);
        }
    }

    public void beginRotationDrag()
    {
        if (selectedObject != null)
        {
            startRotation = selectedObject.transform.rotation;
        }
    }

    public void endRotationDrag()
    {
        if (selectedObject != null)
        {
            ICommand command = new RotateCommand(selectedObject.gameObject, startRotation, selectedObject.transform.rotation);
            CommandInvoker.ExeqteCommand(command);
        }
    }

    public void updateRotation() //метод обновления поворота выбранного объекта
    {
        if (selectedObject != null)
        {
            Vector3 rotation = selectedObject.transform.eulerAngles;
            rotation.y = rotationSlider.value;
            selectedObject.transform.eulerAngles = rotation;

            if (rotationText != null)
                rotationText.text = "Поворот: " + Mathf.RoundToInt(rotationSlider.value);
        }
    }

    public void deleteObject() // метод удаления выбранного объекта
    {
        ICommand command = new DelCommand(selectedObject.gameObject);
        CommandInvoker.ExeqteCommand(command);
    }

    private void Start()
    {
        clearPanel();
    }
}