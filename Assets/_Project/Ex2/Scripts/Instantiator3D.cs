using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

public class Instantiator3D : MonoBehaviour
{
    [SerializeField] private GameObject _cube;
    [SerializeField] private Transform _parent;
    [SerializeField] private int _cubeRows;
    [SerializeField] private int _cubeColumns;
    [SerializeField] private int _cubeDeapth;
    [SerializeField] private float _OffsetX;
    [SerializeField] private float _OffsetY;
    [SerializeField] private float _OffsetZ;

    private void Start()
    {
        for (int i = 0; i < _cubeDeapth; i++)
        {
            for (int j = 0; j < _cubeRows; j++)
            {
                for (int k = 0; k < _cubeColumns; k++)
                {
                    Vector3 newPosition = new Vector3(_parent.position.x + k * _OffsetX, _parent.position.y + j * _OffsetY, _parent.position.z + i * _OffsetZ);

                    GameObject cubeClone = Instantiate(_cube, newPosition, Quaternion.identity, _parent);
                }
            }
        }
    }
}
