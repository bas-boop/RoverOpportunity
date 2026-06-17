using UnityEngine;
using UnityEngine.UI;

using Gameplay;

namespace Shaders
{
    [RequireComponent(typeof(Image))]
    public sealed class HealthBarFill : MonoBehaviour
    {
        [SerializeField] private Health health;
 
        private Image _image;
        private Material _materialInstance;
 
        private static readonly int fillAmountID = Shader.PropertyToID("_FillAmount");

        private void Awake()
        {
            _image = GetComponent<Image>();
            _materialInstance = new (_image.material);
            _image.material = _materialInstance;
        }
 
        public void Apply()
        {
            if (_materialInstance != null)
                _materialInstance.SetFloat(fillAmountID, health.CurrentHealth * 0.01f);
        }
    }
}