using UnityEngine;

namespace ShapeNSlash.Core
{
    /// <summary>
    /// Renders an infinite-feeling 2D geometric grid by snapping a tiled SpriteRenderer to camera grid steps.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class InfiniteGridBackground : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float cellSize = 2f;
        [SerializeField] private Vector2 coverageSize = new Vector2(120f, 120f);
        [SerializeField] private Color backgroundColor = Color.white;
        [SerializeField] private Color lineColor = new Color(0.89f, 0.91f, 0.95f, 1f);
        [SerializeField] private Color majorLineColor = new Color(0.79f, 0.84f, 0.91f, 1f);
        [SerializeField] private Color dotColor = new Color(0.45f, 0.62f, 0.80f, 0.48f);

        private SpriteRenderer _renderer;

        public void SetCamera(Transform cam)
        {
            cameraTransform = cam;
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            _renderer.sprite = GeometricSpriteFactory.GetGridTileMajorMinor(128, backgroundColor, lineColor, majorLineColor, dotColor);
            _renderer.drawMode = SpriteDrawMode.Tiled;
            _renderer.size = coverageSize;
            _renderer.sortingOrder = -100;
            transform.localScale = Vector3.one * cellSize;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;

            float step = cellSize * 4f;
            float snapX = Mathf.Round(cameraTransform.position.x / step) * step;
            float snapY = Mathf.Round(cameraTransform.position.y / step) * step;
            transform.position = new Vector3(snapX, snapY, 10f);
        }
    }
}
