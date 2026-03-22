using UnityEngine;

[CreateAssetMenu(fileName = "ObjectTemplate", menuName = "Scriptable Objects/ObjectTemplate")]
public class ObjectTemplate : ScriptableObject //шаблон описания объекта
{
    public string objectType; //тип объекта
    public Sprite objectIcon; //иконка объекта
    public GameObject objectPrefab; //шаблон объекта
}