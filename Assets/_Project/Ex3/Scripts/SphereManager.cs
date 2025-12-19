using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SphereManager : MonoBehaviour
{
    [SerializeField] private SphereBounce _sphere;
    [SerializeField] private int _maxSpheres;

    private CubeBuilder _cubeBuilder;
    private Vector3 _randomDir;
    private int _currentSpheres;
    private float _randomSpeed;

    public Vector3 RandomDir { get => _randomDir; set => _randomDir = value; }

    public float RandomSpeed { get => _randomSpeed; set => _randomSpeed = value; }

    private void Start()
    {
        _cubeBuilder = FindObjectOfType<CubeBuilder>();
        
    }

    private void FixedUpdate()
    {
        _randomDir = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        _randomSpeed = Random.Range(10f, 50f);
    }

    public void SpawnSphere()
    {
        if (_currentSpheres < _maxSpheres)
        {
            SphereBounce sphereClone = Instantiate(_sphere, _cubeBuilder._cubeCenter, Quaternion.identity, transform);
            sphereClone.SetUp();
            _currentSpheres++;
        }
    }
}
