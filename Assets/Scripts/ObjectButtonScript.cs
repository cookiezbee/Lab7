using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectButtonScript : MonoBehaviour //скрипт для шаблона кнопки добавления объекта в сцену
{
    [SerializeField] Image objectIcon; //ссылка на изображение
    [SerializeField] TMP_Text objectName; //ссылка на текст

    public void setSprite(Sprite sprite)
    {
        if (objectIcon != null)
            objectIcon.sprite = sprite;
    }

    public void setText(string text)
    {
        if (objectName != null)
            objectName.text = text;
    }
}