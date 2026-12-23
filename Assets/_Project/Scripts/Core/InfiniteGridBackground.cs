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
        [SerializeField] private Color lineColor = new Color(0.86f, 0.89f, 0.93f, 1f);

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

            _renderer.sprite = GeometricSpriteFactory.GetGridTile(128, 3, backgroundColor, lineColor);
            _renderer.drawMode = SpriteDrawMode.Tiled;
            _renderer.size = coverageSize;
            _renderer.sortingOrder = -100;
            transform.localScale = Vector3.one * cellSize;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;

            float snapX = Mathf.Round(cameraTransform.position.x / cellSize) * cellSize;
            float snapY = Mathf.Round(cameraTransform.position.y / cellSize) * cellSize;
            transform.position = new Vector3(snapX, snapY, 10f);
        }
    }
}
