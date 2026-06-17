using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    public sealed class StartingZoomOut : MonoBehaviour
    {
        [SerializeField] private float startSize = 1;
        [SerializeField] private float endSize = 2;
        [SerializeField] private float step = 0.005f;

        [SerializeField] private UnityEvent onStart;
        [SerializeField] private UnityEvent onDone;
        
        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographicSize = startSize;
        }

        private void Start() => StartCoroutine(ZoomOut());

        private IEnumerator ZoomOut()
        {
            onStart?.Invoke();
            yield return new WaitForSeconds(1);
            
            while (_camera.orthographicSize <= endSize)
            {
                _camera.orthographicSize += step;
                Debug.Log("step");
                //yield return new WaitForFixedUpdate();
                yield return new WaitForSeconds(0);
            }

            _camera.orthographicSize = endSize;
            onDone?.Invoke();
            yield return null;
        }
    }
}