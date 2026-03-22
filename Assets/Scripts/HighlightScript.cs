using System.Collections.Generic;
using UnityEngine;

public class HighlightScript : MonoBehaviour //скрипт, отвечающий за подсветку объектов в сцене
{
    [SerializeField] private List<Renderer> renderers; //ссылка на рендереры объектов
    [SerializeField] private Color color = Color.white; //цвет обычной подсветки
    [SerializeField] private Color collisionColor = Color.red; //цвет подсветки при пересечении
    [SerializeField] private Collider objectCollider; //коллайдер объекта
    [SerializeField] private LayerMask objectsLayer; //слой объектов сцены

    private List<Material> materials; //список материалов модели

    private bool isHovered = false; //наведена ли мышь
    private bool isSelected = false; //выбран ли объект
    private bool isColliding = false; //пересекается ли объект с другим

    private void Awake()
    {
        materials = new List<Material>();
        foreach (var renderer in renderers)
            materials.AddRange(new List<Material>(renderer.materials));
    }

    private void Update()
    {
        checkCollision();
    }

    void checkCollision()
    {
        if (objectCollider == null) return;

        Bounds bounds = objectCollider.bounds;

        Collider[] hits = Physics.OverlapBox(
            bounds.center,
            bounds.extents * 0.95f,
            transform.rotation,
            objectsLayer
        );

        bool collisionFound = false;

        foreach (Collider hit in hits)
        {
            if (hit != objectCollider)
            {
                collisionFound = true;
                break;
            }
        }

        if (isColliding != collisionFound)
        {
            isColliding = collisionFound;
            RefreshHighlight();
        }
    }

    void RefreshHighlight()
    {
        bool val = isHovered || isSelected || isColliding;

        if (val)
        {
            Color currentColor = isColliding ? collisionColor : color;

            foreach (var material in materials)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", currentColor);
            }
        }
        else
        {
            foreach (var material in materials)
                material.DisableKeyword("_EMISSION");
        }
    }

    public void SetSelected(bool val) //постоянное выделение выбранного объекта
    {
        isSelected = val;
        RefreshHighlight();
    }

    private void OnMouseEnter()
    {
        isHovered = true;
        RefreshHighlight();
    }

    private void OnMouseExit()
    {
        isHovered = false;
        RefreshHighlight();
    }
}