using UnityEngine;
using ShapeNSlash.Core;
using ShapeNSlash.Progression;

namespace ShapeNSlash.Progression
{
    /// <summary>
    /// Collectible green EXP gem dropped by defeated enemies. Smoothly magnetizes toward the player within pickup radius.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ExpGem : MonoBehaviour
    {
        [SerializeField] private int expValue = 25;
        [SerializeField] private float magnetSpeed = 12f;
        [SerializeField] private float collectDistance = 0.55f;
        [SerializeField] private Color gemColor = new Color(0.14f, 0.74f, 0.36f, 1f);

        private Transform _player;
        private ExpManager _expManager;
        private bool _isMagnetizing;
        private float _bobSeed;
        private Vector3 _baseScale = new Vector3(0.42f, 0.42f, 1f);

        public static ExpGem Spawn(Vector2 position, int amount)
        {
            GameObject gemObj = new GameObject("PF_ExpGem");
            gemObj.transform.position = new Vector3(position.x, position.y, 0f);

            SpriteRenderer sr = gemObj.AddComponent<SpriteRenderer>();
            sr.sprite = GeometricSpriteFactory.GetStyledPolygon(4, new Color(0.14f, 0.78f, 0.42f, 1f), 256, 0f);
            sr.color = Color.white;
            sr.sortingOrder = 3;

            ExpGem gem = gemObj.AddComponent<ExpGem>();
            gem.expValue = Mathf.Max(1, amount);
            return gem;
        }

        private void Awake()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr.sprite == null)
                sr.sprite = GeometricSpriteFactory.GetStyledPolygon(4, gemColor, 256, 0f);
            sr.color = Color.white;
            sr.sortingOrder = 3;

            transform.localScale = _baseScale;
            _bobSeed = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Start()
        {
            _expManager = Object.FindAnyObjectByType<ExpManager>();
            if (_expManager != null)
                _player = _expManager.transform;
        }

        private void Update()
        {
            if (_expManager == null)
            {
                _expManager = Object.FindAnyObjectByType<ExpManager>();
                if (_expManager != null) _player = _expManager.transform;
                return;
            }

            Vector2 toPlayer = (Vector2)_player.position - (Vector2)transform.position;
            float dist = toPlayer.magnitude;

            if (dist <= _expManager.PickupRadius)
                _isMagnetizing = true;

            if (_isMagnetizing)
            {
                float step = magnetSpeed * Time.deltaTime;
                transform.position = Vector2.MoveTowards(transform.position, _player.position, step);

                if (dist <= collectDistance || Vector2.Distance(transform.position, _player.position) <= collectDistance)
                {
                    _expManager.AddExp(expValue);
                    Destroy(gameObject);
                }
            }
            else
            {
                // Subtle breathing pulse for readability on white background
                float pulse = 1f + Mathf.Sin(Time.time * 4f + _bobSeed) * 0.08f;
                transform.localScale = _baseScale * pulse;
            }
        }
    }
}
