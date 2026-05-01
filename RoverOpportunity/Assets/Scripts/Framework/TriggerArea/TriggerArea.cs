using System;
using UnityEngine;

using Framework.Extensions;

namespace Framework.TriggerArea
{
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(SphereCollider))]
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(MeshFilter))]
    public sealed class TriggerArea : TriggerAreaBase
    {
        private const string FBX_SUFFIX = ".fbx";

        [SerializeField] private StandardMeshes shapeToUse;

        private MeshFilter _meshFilter;
        private BoxCollider _boxCollider;
        private SphereCollider _sphereCollider;
        private CapsuleCollider _capsuleCollider;

        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider>();
            _sphereCollider = GetComponent<SphereCollider>();
            _capsuleCollider = GetComponent<CapsuleCollider>();

            _boxCollider.isTrigger = true;
            _sphereCollider.isTrigger = true;
            _capsuleCollider.isTrigger = true;

            _meshFilter = GetComponent<MeshFilter>();
            
            if (!shouldKeepRenderer)
                _meshFilter.mesh = null;
        }

        private void OnTriggerEnter(Collider other) => HandleEnter(other.gameObject);
        private void OnTriggerExit(Collider other) => HandleExit(other.gameObject);
        
        public void TestTrigger() => Debug.Log(shapeToUse);

#if UNITY_EDITOR
        private void OnValidate() => UpdateShape();

        protected override void UpdateShape()
        {
            _meshFilter = GetComponent<MeshFilter>();
            _meshFilter.mesh = Resources.GetBuiltinResource<Mesh>(shapeToUse.GetStringValue() + FBX_SUFFIX);

            _boxCollider = GetComponent<BoxCollider>();
            _sphereCollider = GetComponent<SphereCollider>();
            _capsuleCollider = GetComponent<CapsuleCollider>();

            switch (shapeToUse)
            {
                case StandardMeshes.CUBE:
                    _boxCollider.enabled = true;
                    _sphereCollider.enabled = false;
                    _capsuleCollider.enabled = false;
                    break;
                case StandardMeshes.SPHERE:
                    _boxCollider.enabled = false;
                    _sphereCollider.enabled = true;
                    _capsuleCollider.enabled = false;
                    break;
                case StandardMeshes.CAPSULE:
                    _boxCollider.enabled = false;
                    _sphereCollider.enabled = false;
                    _capsuleCollider.enabled = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
#endif
    }
}