using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Cursor : MonoBehaviour //скрипт, отвечающий за выбор и перемещение объектов
{
    [SerializeField] LayerMask ground; //слой, на котором находится поверхность для размещения объектов
    [SerializeField] LayerMask objects; //слой, на котором находятся объекты сцены
    [SerializeField] ObjectPanelScript objectPanel; //ссылка на панель для редактирования параметров объектов

    GameObject selectedObject = null; //ссылка на выбранный объект

    bool drag = false; //перемещается ли выбранный объект в данный момент
    Vector2 mPos; //позиция курсора мыши в экранных координатах
    bool cursorOnUI = false; //находится ли курсор мыши над элементом интерфейса

    Vector3 startingPosition; // исходная позиция объекта

    private void Update()
    {
        cursorOnUI = EventSystem.current.IsPointerOverGameObject(); //находится ли курсор над элементом интерфейса
    }

    public void updatePanel() //метод вызова обновления информации о выбранном объекте
    {
        if (selectedObject != null)
            objectPanel.setObject(selectedObject.GetComponent<ObjectDescription>());
    }

    void clearPanel() //метод вызывающий очистку панели
    {
        objectPanel.clearPanel();
    }

    GameObject castRay() //метод, осуществляющий поиск пересечения луча и объектов в сцене
    {
        Ray ray = Camera.main.ScreenPointToRay(mPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000, objects))
            return hit.transform.gameObject;

        return null;
    }

    public void select(GameObject go) //метод, описывающий действия при выборе объекта в сцене
    {
        if (selectedObject == go) return;
        if (selectedObject != null) deselect();

        selectedObject = go;

        selectedObject.GetComponent<HighlightScript>().SetSelected(true);
        updatePanel();

        startingPosition = selectedObject.transform.position; //сохранение исходной позиции объекта
    }

    public void deselect() //метод, описывающий действия при сбросе выбора объекта в сцене
    {
        if (selectedObject != null)
        {
            selectedObject.GetComponent<HighlightScript>().SetSelected(false);
            selectedObject = null;
        }
    }

    private void mouseDown() //при нажатии ЛКМ
    {
        GameObject go = castRay();

        if (go != null)
        {
            select(go);
            drag = true;
        }
        else
        {
            clearPanel();
            deselect();
        }
    }

    private void mouseUp() //метод, описывающий действия при отжатии левой кнопки мыши
    {
        drag = false;
        if (selectedObject != null) //если выбран объект
        {
            //команда на перемещение объекта
            ICommand command = new MoveCommand(selectedObject, startingPosition, selectedObject.transform.position);
            CommandInvoker.ExeqteCommand(command);

            startingPosition = selectedObject.transform.position; //обновление исходной позиции объекта
        }
    }

    public void OnClick(InputValue button) //обработчик ЛКМ
    {
        if (cursorOnUI) return;

        bool pressed = button.isPressed;

        if (pressed)
            mouseDown();
        else
            mouseUp();
    }

    public void OnPoint(InputValue mousePosition) //движение мыши
    {
        mPos = mousePosition.Get<Vector2>();

        if (drag == true)
        {
            Ray ray = Camera.main.ScreenPointToRay(mPos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 1000, ground))
                selectedObject.transform.position = hit.point;
        }
    }
}