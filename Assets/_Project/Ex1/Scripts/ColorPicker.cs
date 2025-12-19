using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    private ColorManager _colorManager;

    private Color _selectedColor;

    private void Awake()
    {
        _colorManager = FindObjectOfType<ColorManager>();
    }

    private void OnMouseDown()
    {
        _selectedColor = GetComponent<Renderer>().material.color;
        _colorManager.SetColor(_selectedColor);
    }
}
