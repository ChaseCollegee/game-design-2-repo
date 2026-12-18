using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UpdateHealthBar : MonoBehaviour
{
    public PlayerStatsSO playerStats;

    public List<GameObject> hearts;

    [Header("Heart Sprites")]
    public Sprite fullHeart;
    public Sprite emptyHeart;

    private readonly List<Image> heartImages = new List<Image>();

    void Awake()
    {
        foreach (GameObject heart in hearts)
        {
            heartImages.Add(heart != null ? heart.GetComponent<Image>() : null);
        }
    }

    void OnEnable()
    {
        playerStats.OnPlayerHealthChange += UpdateHealthBarUI;
    }

    void OnDisable()
    {
        playerStats.OnPlayerHealthChange -= UpdateHealthBarUI;
    }

    public void UpdateHealthBarUI(int health)
    {
        int currentHearts = playerStats.GetHearts();
        int maxHearts = playerStats.hearts;

        for (int i = 0; i < hearts.Count; i++)
        {
            // Slots beyond the player's max health stay hidden
            bool withinMax = i < maxHearts;
            hearts[i].SetActive(withinMax);
            if (!withinMax) continue;

            Image image = heartImages[i];
            if (image != null)
            {
                image.sprite = i < currentHearts ? fullHeart : emptyHeart;
            }
        }
    }
}
