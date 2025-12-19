using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetColor : MonoBehaviour
{
    private ColorManager _colorManager;
    private Camera _camera;
    private MeshRenderer _mRenderer;

    private void Awake()
    {
        _camera = Camera.main;
        _mRenderer = GetComponent<MeshRenderer>();
        _colorManager = FindObjectOfType<ColorManager>();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Vector3 mouseScreenPos = Input.mousePosition;

            Ray ray = _camera.ScreenPointToRay(mouseScreenPos);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent<SetColor>(out var gridQuad))
                {
                    gridQuad.GetComponent<MeshRenderer>().material.color = _colorManager.CurrentColor;
                }           
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            _mRenderer.material.SetColor("_BaseColor", Color.white);
        }
    }
}
