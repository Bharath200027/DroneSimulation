using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportAction : ActionPerformer
{
    [SerializeField]
    private MeshRenderer[] _meshes;
    [SerializeField]
    private CapsuleCollider _collider;

    [SerializeField]
    private bool isEnabled;

    public override void PerfromAction()
    {
        foreach (MeshRenderer m in _meshes)
        {
            m.enabled = isEnabled;
        }
        _collider.enabled = isEnabled;
    }

    private void Start()
    {
        if(_meshes == null)
        {
            _meshes = gameObject.GetComponentsInChildren<MeshRenderer>();
            _collider = GetComponent<CapsuleCollider>();
        }
        
    }


}
