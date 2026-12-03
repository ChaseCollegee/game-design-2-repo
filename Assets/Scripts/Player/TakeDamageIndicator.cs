using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TakeDamageIndicator : MonoBehaviour
{
    public List<SpriteRenderer> indicatorSprite;

    public IEnumerator TakeDamageCoroutine()
    {
        foreach (var sprite in indicatorSprite)
        {
            sprite.color = Color.red;
        }
        yield return new WaitForSeconds(0.2f);
        foreach (var sprite in indicatorSprite)
        {
            sprite.color = Color.white;
        }
    }

    public void TakeDamage()
    {
        StartCoroutine(TakeDamageCoroutine());
    }


}
