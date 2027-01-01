using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using ShapeNSlash.Core;

namespace ShapeNSlash.Player
{
    /// <summary>
    /// Handles 1-input drag-and-release slingshot movement (MEC-01) and aim trajectory preview.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class SlingshotController : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private SlingshotConfig config;

        [Header("Visuals")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private LineRenderer aimLine;
        [SerializeField] private Color aimStartColor = new Color(0.06f, 0.62f, 0.78f, 0.92f);
        [SerializeField] private Color aimMaxColor = new Color(1f, 0.48f, 0.10f, 0.96f);
        [SerializeField] private Color trailColor = new Color(0.12f, 0.84f, 0.95f, 0.65f);

        private LineRenderer _aimArrow;
        private TrailRenderer _dashTrail;

        public event Action<Vector2, float> OnDashStarted;
        public event Action OnDashCompleted;

        public bool IsDashing { get; private set; }
        public bool IsInvulnerableFromDash => IsDashing || Time.time < _dashGraceUntil;
        public Vector2 LastDashDirection { get; private set; } = Vector2.right;

        private Rigidbody2D _rb;
        private bool _isDragging;
        private Vector2 _dragStartScreen;
        private Vector2 _aimDirection;
        private float _plannedDashDistance;

        private Vector2 _dashStartPos;
        private Vector2 _dashTargetPos;
        private float _dashElapsed;
        private float _dashGraceUntil;

        private readonly List<RaycastResult> _uiRaycastResults = new List<RaycastResult>(8);
        private EventSystem _cachedEventSystem;
        private PointerEventData _pointerEventData;

        public SlingshotConfig RuntimeConfig => config;

        public void SetTrailColor(Color color)
        {
            trailColor = new Color(color.r, color.g, color.b, 0.65f);
            if (_dashTrail != null)
            {
                _dashTrail.startColor = trailColor;
                _dashTrail.endColor = new Color(color.r, color.g, color.b, 0f);
            }
        }

        public void SetConfig(SlingshotConfig newConfig)
        {
            config = newConfig != null ? Instantiate(newConfig) : ScriptableObject.CreateInstance<SlingshotConfig>();
        }

        public void CancelDrag()
        {
            if (!_isDragging && (aimLine == null || !aimLine.enabled)) return;
            _isDragging = false;
            _plannedDashDistance = 0f;
            HideAimLine();
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.linearDamping = 14f;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            config = config != null ? Instantiate(config) : ScriptableObject.CreateInstance<SlingshotConfig>();

            if (visualRoot == null)
                visualRoot = transform;

            SetupAimLine();
            SetupDashTrail();
        }

        private void Update()
        {
            if (HitstopHelper.IsGamePaused || Time.timeScale <= 0f)
            {
                CancelDrag();
                return;
            }

            HandlePointerInput();
        }

        private void FixedUpdate()
        {
            if (!IsDashing)
            {
                if (_rb.linearVelocity.sqrMagnitude > 0f)
                    _rb.linearVelocity = Vector2.zero;
                return;
            }

            _dashElapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(_dashElapsed / config.dashDuration);
            float eased = config.dashEaseCurve != null ? config.dashEaseCurve.Evaluate(t) : t;

            Vector2 nextPos = Vector2.LerpUnclamped(_dashStartPos, _dashTargetPos, eased);
            _rb.MovePosition(nextPos);

            // Subtle squash-and-stretch along dash axis
            float stretch = Mathf.Lerp(1.22f, 1f, t);
            float squash = Mathf.Lerp(0.82f, 1f, t);
            visualRoot.localScale = new Vector3(stretch, squash, 1f);

            if (t >= 1f)
            {
                IsDashing = false;
                _dashGraceUntil = Time.time + config.postDashGraceSeconds;
                _rb.linearVelocity = Vector2.zero;
                visualRoot.localScale = Vector3.one;
                if (_dashTrail != null) _dashTrail.emitting = false;
                OnDashCompleted?.Invoke();
            }
        }

        private void HandlePointerInput()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null) return;

            Vector2 screenPos = pointer.position.ReadValue();

            if (pointer.press.wasPressedThisFrame)
            {
                if (IsPointerOverUI(screenPos))
                    return;

                _isDragging = true;
                _dragStartScreen = screenPos;
                _plannedDashDistance = 0f;
                HideAimLine();
            }

            if (_isDragging && pointer.press.isPressed)
            {
                UpdateAim(screenPos);
            }

            if (_isDragging && pointer.press.wasReleasedThisFrame)
            {
                _isDragging = false;
                HideAimLine();

                if (_plannedDashDistance > 0f)
                {
                    StartDash(_aimDirection, _plannedDashDistance);
                }
            }
        }

        private void UpdateAim(Vector2 currentScreenPos)
        {
            Vector2 delta = currentScreenPos - _dragStartScreen;
            float pixelDist = delta.magnitude;

            if (pixelDist < config.dragDeadzonePixels)
            {
                _plannedDashDistance = 0f;
                HideAimLine();
                return;
            }

            Vector2 rawDir = delta / pixelDist;
            _aimDirection = config.invertPullDirection ? -rawDir : rawDir;

            float pullRatio = Mathf.Clamp01(
                (pixelDist - config.dragDeadzonePixels) /
                Mathf.Max(1f, config.maxDragPixels - config.dragDeadzonePixels)
            );

            _plannedDashDistance = Mathf.Lerp(config.minDashDistance, config.maxDashDistance, pullRatio);
            DrawAimLine(_aimDirection, _plannedDashDistance, pullRatio);
        }

        private void StartDash(Vector2 direction, float distance)
        {
            LastDashDirection = direction.normalized;
            _dashStartPos = _rb.position;
            _dashTargetPos = _dashStartPos + LastDashDirection * distance;
            _dashElapsed = 0f;
            IsDashing = true;

            float angle = Mathf.Atan2(LastDashDirection.y, LastDashDirection.x) * Mathf.Rad2Deg;
            visualRoot.rotation = Quaternion.Euler(0f, 0f, angle);
            if (_dashTrail != null) _dashTrail.emitting = true;

            OnDashStarted?.Invoke(LastDashDirection, distance);
        }

        private void SetupAimLine()
        {
            if (aimLine == null)
            {
                GameObject lineObj = new GameObject("AimIndicator");
                lineObj.transform.SetParent(transform, false);
                aimLine = lineObj.AddComponent<LineRenderer>();
            }

            aimLine.useWorldSpace = true;
            aimLine.positionCount = 2;
            aimLine.startWidth = 0.16f;
            aimLine.endWidth = 0.06f;
            aimLine.numCapVertices = 4;
            aimLine.sortingOrder = 10;

            if (aimLine.sharedMaterial == null)
                aimLine.material = new Material(Shader.Find("Sprites/Default"));

            if (_aimArrow == null)
            {
                GameObject arrowObj = new GameObject("AimArrowhead");
                arrowObj.transform.SetParent(transform, false);
                _aimArrow = arrowObj.AddComponent<LineRenderer>();
                _aimArrow.useWorldSpace = true;
                _aimArrow.positionCount = 3;
                _aimArrow.startWidth = 0.11f;
                _aimArrow.endWidth = 0.11f;
                _aimArrow.numCapVertices = 3;
                _aimArrow.numCornerVertices = 3;
                _aimArrow.sortingOrder = 11;
                _aimArrow.material = new Material(Shader.Find("Sprites/Default"));
            }

            HideAimLine();
        }

        private void SetupDashTrail()
        {
            if (_dashTrail != null) return;
            GameObject trailObj = new GameObject("DashWakeTrail");
            trailObj.transform.SetParent(transform, false);
            _dashTrail = trailObj.AddComponent<TrailRenderer>();
            _dashTrail.time = 0.22f;
            _dashTrail.minVertexDistance = 0.08f;
            _dashTrail.startWidth = 0.72f;
            _dashTrail.endWidth = 0.05f;
            _dashTrail.numCapVertices = 4;
            _dashTrail.sortingOrder = 1;
            _dashTrail.emitting = false;
            _dashTrail.material = new Material(Shader.Find("Sprites/Default"));
            _dashTrail.startColor = trailColor;
            _dashTrail.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0f);
        }

        private void DrawAimLine(Vector2 direction, float distance, float pullRatio)
        {
            if (aimLine == null) return;

            aimLine.enabled = true;
            Vector3 start = transform.position;
            Vector3 end = start + (Vector3)(direction * distance);
            aimLine.SetPosition(0, start);
            aimLine.SetPosition(1, end);

            Color c = Color.Lerp(aimStartColor, aimMaxColor, pullRatio);
            aimLine.startColor = new Color(c.r, c.g, c.b, 0.35f);
            aimLine.endColor = c;

            if (_aimArrow != null)
            {
                _aimArrow.enabled = true;
                Vector2 perp = new Vector2(-direction.y, direction.x);
                Vector3 leftWing = end - (Vector3)(direction * 0.42f) + (Vector3)(perp * 0.28f);
                Vector3 rightWing = end - (Vector3)(direction * 0.42f) - (Vector3)(perp * 0.28f);
                _aimArrow.SetPosition(0, leftWing);
                _aimArrow.SetPosition(1, end);
                _aimArrow.SetPosition(2, rightWing);
                _aimArrow.startColor = c;
                _aimArrow.endColor = c;
            }
        }

        private void HideAimLine()
        {
            if (aimLine != null)
                aimLine.enabled = false;
            if (_aimArrow != null)
                _aimArrow.enabled = false;
        }

        private bool IsPointerOverUI(Vector2 screenPos)
        {
            EventSystem current = EventSystem.current;
            if (current == null) return false;

            if (_cachedEventSystem != current || _pointerEventData == null)
            {
                _cachedEventSystem = current;
                _pointerEventData = new PointerEventData(current);
            }

            _pointerEventData.position = screenPos;
            _uiRaycastResults.Clear();
            current.RaycastAll(_pointerEventData, _uiRaycastResults);
            return _uiRaycastResults.Count > 0;
        }
    }
}
