using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereBounce : MonoBehaviour
{
    private SphereManager _sphereManager;
    private Rigidbody _rb;

    private void Awake()
    {
        _sphereManager = FindObjectOfType<SphereManager>();
    }

    public void SetUp()
    {
        if (_rb == null) _rb = GetComponent<Rigidbody>();
        _rb.velocity = _sphereManager.RandomDir * _sphereManager.RandomSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent<MeshRenderer>(out var Mrender))
        {
            Color randomColor = new Color(Random.value, Random.value, Random.value);
            Mrender.material.color = randomColor;
        }

        _sphereManager.RandomDir = Vector3.Reflect(_sphereManager.RandomDir, transform.forward).normalized;
        _sphereManager.SpawnSphere();        

        SetUp();
    }
}
