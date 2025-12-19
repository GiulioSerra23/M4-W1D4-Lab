using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickerInstantiator : Instatiator2D
{
    private Color[] colors = { Color.white, Color.black, Color.red, Color.green, Color.blue, Color.grey };
    private MeshRenderer _Mrenderer;

    protected override void Start()
    {
        for (int i = 0; i < _quadRows; i++)
        {
            for (int j = 0; j < _quadColumns; j++)
            {
                Vector3 newPosition = new Vector3(_parent.position.x + j * _OffsetX, _parent.position.y + i * _OffsetY, _parent.position.z);

                GameObject quadClone = Instantiate(_quad, newPosition, Quaternion.identity, _parent);

                _Mrenderer = quadClone.GetComponent<MeshRenderer>();

                _Mrenderer.material.color = colors[(i * _quadColumns + j) % colors.Length];
            }
        }
        _parent.transform.rotation = Quaternion.Euler(90f, 0, 0);
    }
}
