using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Canvas.GameHud
{
    public sealed class NavigationArrow : MonoBehaviour
    {
        private const float HALF = 0.5f;
        private const float QUARTER_CIRCLE = 90;
        private const float SCALE_MINIMAL = 0.0001f;

        [Header("Scene References")]
        [SerializeField] private Transform target;
        [SerializeField] private Transform player;

        [Header("UI References")]
        [SerializeField] private Image arrowImage;
        [SerializeField] private TextMeshProUGUI distanceText;

        [Header("Screen Edge Settings")]
        [SerializeField] private float edgePadding = 48f;

        [Header("Arrival / Fade")]
        [SerializeField] private float arrivalHalfWidth = 3f;
        [SerializeField] private float arrivalHalfHeight = 1.5f;
        [SerializeField, Range(0f, 1f)] private float fadeInnerScale = 0.25f;

        [Header("Animation")]
        [SerializeField] private float rotationSpeed = 20f;
        [SerializeField] private float moveSpeed = 20f;

        [Header("Label")]
        [SerializeField] private string distanceFormat = "{0:F1}M";

        private CanvasGroup _group;
        private RectTransform _rect;
        private Camera _cam;
        private float _currentAngle;
        private Vector2 _currentPos;
        
        private float HalfW => Screen.width * HALF - edgePadding;
        private float HalfH => Screen.height * HALF - edgePadding;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _group = GetComponent<CanvasGroup>();

            if (_group == null)
                _group = gameObject.AddComponent<CanvasGroup>();

            _cam = Camera.main;
            _currentPos = Vector2.zero;
        }

        private void LateUpdate()
        {
            if (!(target && player && _cam))
                return;

            Vector2 delta = GetDelta();
            float distance = delta.magnitude;
            float capsuleT = CalculateCapsuleT(delta);
            Vector3 screenPos = GetScreenPosition();
            Vector2 dir = GetScreenDirection(screenPos);

            UpdateRotation(dir);
            UpdatePosition(screenPos, dir);
            UpdateDistanceText(distance, capsuleT);
            UpdateFade(capsuleT);
        }

        private Vector2 GetDelta() =>
            new (
                target.position.x - player.position.x,
                target.position.y - player.position.y
            );

        private float CalculateCapsuleT(Vector2 delta)
        {
            float cx = Mathf.Max(0f, Mathf.Abs(delta.x) - (arrivalHalfWidth - arrivalHalfHeight));
            float capsuleDist = Mathf.Sqrt(cx * cx + delta.y * delta.y);
            return capsuleDist / arrivalHalfHeight;
        }
        
        private Vector3 GetScreenPosition() => _cam.WorldToScreenPoint(target.position);

        private Vector2 GetScreenDirection(Vector3 screenPos)
        {
            Vector2 screenCentre = new (Screen.width * HALF, Screen.height * HALF);
            Vector2 dir = new Vector2(screenPos.x, screenPos.y) - screenCentre;

            if (screenPos.z < 0f)
                dir = -dir;

            return dir;
        }
        
        private void UpdateRotation(Vector2 dir)
        {
            float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - QUARTER_CIRCLE;
            _currentAngle = Mathf.LerpAngle(_currentAngle, targetAngle, Time.deltaTime * rotationSpeed);

            if (arrowImage != null)
                arrowImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _currentAngle);
        }
        
        private void UpdatePosition(Vector3 screenPos, Vector2 dir)
        {
            Vector2 screenCentre = new (Screen.width * HALF, Screen.height * HALF);

            bool isOnScreen = screenPos.z > 0f
                              && screenPos.x > edgePadding
                              && screenPos.x < Screen.width - edgePadding
                              && screenPos.y > edgePadding
                              && screenPos.y < Screen.height - edgePadding;

            Vector2 targetPos = isOnScreen
                ? new Vector2(screenPos.x, screenPos.y) - screenCentre
                : ClampToEdge(dir.normalized);

            _currentPos = Vector2.Lerp(_currentPos, targetPos, Time.deltaTime * moveSpeed);
            _rect.anchoredPosition = _currentPos;
        }
        
        private void UpdateDistanceText(float distance, float capsuleT)
        {
            if (distanceText == null)
                return;

            distanceText.text = capsuleT > fadeInnerScale
                ? string.Format(distanceFormat, distance)
                : string.Empty;
        }

        private void UpdateFade(float capsuleT)
        {
            _group.alpha = Mathf.Clamp01(
                Mathf.InverseLerp(fadeInnerScale, 1f, capsuleT)
            );
        }
        
        private Vector2 ClampToEdge(Vector2 dir)
        {
            if (dir == Vector2.zero)
                return dir;

            float scaleX = HalfW / Mathf.Abs(dir.x + SCALE_MINIMAL);
            float scaleY = HalfH / Mathf.Abs(dir.y + SCALE_MINIMAL);
            return dir * Mathf.Min(scaleX, scaleY);
        }
    }
}