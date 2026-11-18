using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Persistent loader: fades out, loads the destination scene, moves the player to the
/// spawn point, then fades back in. Creates itself (and its fade overlay) on first use,
/// so no scene setup is required. You can still place one in a scene to tweak settings.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    private static SceneLoader instance;

    public static SceneLoader Instance
    {
        get
        {
            if (instance == null)
                new GameObject("Scene Loader").AddComponent<SceneLoader>(); // Awake sets instance
            return instance;
        }
    }

    [Header("Fade")]
    [Tooltip("Optional. Leave empty and a black full-screen overlay is created automatically.")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private Color fadeColor = Color.black;
    [SerializeField, Min(0f)] private float fadeDuration = 0.3f;

    [Header("Player")]
    [SerializeField] private string playerTag = "Player";

    [Tooltip("Sets Time.timeScale to 0 while fading out and loading, so the player can't move or hit other triggers.")]
    [SerializeField] private bool pauseTimeDuringTransition = true;

    public bool IsTransitioning { get; private set; }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        if (fadeGroup == null) fadeGroup = CreateFadeOverlay();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public void TransitionTo(SceneTransitionSetting destination)
    {
        if (IsTransitioning || destination == null) return;
        StartCoroutine(TransitionRoutine(destination));
    }

    private IEnumerator TransitionRoutine(SceneTransitionSetting destination)
    {
        IsTransitioning = true;

        float previousTimeScale = Time.timeScale;
        if (pauseTimeDuringTransition) Time.timeScale = 0f;

        // 1. Fade out
        yield return Fade(1f);

        // 2. Load the new scene. Its SpawnPoints run Awake during loading,
        //    so the SpawnPointID positions are fresh by the time this finishes.
        AsyncOperation load = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(destination.SceneName, LoadSceneMode.Single);
        if (load == null)
        {
            Debug.LogError($"SceneLoader: couldn't load '{destination.SceneName}'. " +
                           "Check the name and that it's in the build scene list.");
        }
        else
        {
            yield return load;

            // 3. Move the player while the screen is still covered
            PlacePlayer(destination.SpawnPoint);
        }

        if (pauseTimeDuringTransition) Time.timeScale = previousTimeScale;

        // Give the new scene one frame so Start() methods and cameras settle on the new position
        yield return null;

        // 4. Fade in
        yield return Fade(0f);

        IsTransitioning = false;
    }

    private void PlacePlayer(SpawnPointID spawnPoint)
    {
        if (spawnPoint == null) return;

        if (!spawnPoint.HasActiveSpawnPoint)
        {
            Debug.LogWarning($"SceneLoader: no SpawnPoint using '{spawnPoint.name}' exists in the loaded scene.");
            return;
        }

        GameObject player = GameObject.FindWithTag(playerTag);
        if (player == null)
        {
            Debug.LogWarning($"SceneLoader: no GameObject tagged '{playerTag}' found after loading.");
            return;
        }

        Vector2 target = spawnPoint.Position;

        if (player.TryGetComponent(out Rigidbody2D rb))
        {
            rb.position = target;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.angularVelocity = 0f;
        }

        // Keep the player's original Z so 2D sorting/camera depth isn't affected
        player.transform.position = new Vector3(target.x, target.y, player.transform.position.z);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        fadeGroup.blocksRaycasts = true;

        float startAlpha = fadeGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled so it works while timeScale is 0
            fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
        fadeGroup.blocksRaycasts = targetAlpha > 0f;
    }

    private CanvasGroup CreateFadeOverlay()
    {
        var canvasObject = new GameObject("Fade Canvas",
            typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // draw on top of all other UI

        var imageObject = new GameObject("Fade Image", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        var rect = (RectTransform)imageObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        imageObject.GetComponent<Image>().color = fadeColor;

        return canvasObject.GetComponent<CanvasGroup>();
    }
}
