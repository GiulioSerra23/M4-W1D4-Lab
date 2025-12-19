using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CubeBuilder : MonoBehaviour
{
    [SerializeField] private GameObject _cube;
    [SerializeField] private Transform _parent;
    [SerializeField] private int _cubeSize;
    [SerializeField] private float _offSet;

    public Vector3 _cubeCenter;

    private void Start()
    {
        _cubeCenter = _parent.position * 0.5f;

        float parentOffset = (_cubeSize - 1) * _offSet * 0.5f;

        for (int i = 0; i < _cubeSize; i++)
        {
            for (int j = 0; j < _cubeSize; j++)
            {
                for (int k = 0; k < _cubeSize; k++)
                {
                    Vector3 newPosition = new Vector3(k * _offSet - parentOffset, j * _offSet - parentOffset, i * _offSet - parentOffset);

                    if (k == 0 || k == _cubeSize - 1 || j == 0 || j == _cubeSize - 1 || i == 0 || i == _cubeSize - 1)
                    {
                        GameObject cubeClone = Instantiate(_cube, _parent.position + newPosition, Quaternion.identity, _parent);
                    }
                    
                }
            }
        }

        FindObjectOfType<SphereManager>().SpawnSphere();
    }
}
