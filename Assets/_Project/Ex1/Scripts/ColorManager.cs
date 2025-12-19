using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorManager : MonoBehaviour
{
    [SerializeField] private GameObject _quad;
    [SerializeField] private Transform _parent;

    private MeshRenderer _Mrenderer;

    public Color CurrentColor { get; private set; }

    private void Start()
    {
        GameObject quadClone = Instantiate(_quad, _parent.position, _quad.transform.localRotation, _parent);
        _Mrenderer = quadClone.GetComponent<MeshRenderer>();
    }

    public void SetColor(Color newColor)
    {
        CurrentColor = newColor;
        _Mrenderer.material.color = CurrentColor;
    }
}
