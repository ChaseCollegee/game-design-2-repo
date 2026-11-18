using UnityEngine;

public class PurificationBlocker : MonoBehaviour
{
    //Reference to global object, feel free to change
    [SerializeField] private PurificationManager purificationScript;
    [SerializeField] private int purificationThreshold = 0;

    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private bool purified = false;

    void Awake()
    {
        if (purificationScript == null)
        {
            purificationScript = FindAnyObjectByType<PurificationManager>();
        }
    }

    void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (purificationScript != null && boxCollider != null && !purified)
        {
            if (purificationScript.getPurification() >= purificationThreshold)
            {
                purified = true;
                
                boxCollider.enabled = false;

                if (spriteRenderer != null)
                {
                    Color currentColor = spriteRenderer.color;

                    currentColor.a = 0.5f;

                    spriteRenderer.color = currentColor;
                }
                
            }
        }
    }
}
