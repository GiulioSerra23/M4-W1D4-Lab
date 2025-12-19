using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Instatiator2D : MonoBehaviour
{
    [SerializeField] protected GameObject _quad;
    [SerializeField] protected Transform _parent;
    [SerializeField] protected int _quadRows;
    [SerializeField] protected int _quadColumns;
    [SerializeField] protected float _OffsetX;
    [SerializeField] protected float _OffsetY;

    protected virtual void Start()
    {
        for (int i = 0; i < _quadRows; i++)
        {
            for (int j = 0; j < _quadColumns; j++)
            {
                Vector3 newPosition = new Vector3(_parent.position.x + j * _OffsetX, _parent.position.y + i * _OffsetY, _parent.position.z);

                GameObject quadClone = Instantiate(_quad, newPosition, Quaternion.identity, _parent);
            }
        }
        _parent.transform.rotation = Quaternion.Euler(90f, 0, 0);
    }
}
