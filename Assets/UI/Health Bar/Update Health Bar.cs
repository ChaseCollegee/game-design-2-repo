using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UpdateHealthBar : MonoBehaviour
{
    public PlayerStatsSO playerStats;

    public List<GameObject> hearts;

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
        int heartAmount = playerStats.GetHearts();
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < heartAmount)
            {
                hearts[i].SetActive(true);
            }
            else
            {
                hearts[i].SetActive(false);
            }
        }
    }
}
