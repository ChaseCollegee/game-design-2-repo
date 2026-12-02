using UnityEngine;

public class CampButton : MonoBehaviour
{
    public SceneTransitionSetting destination;

    public void PressCampButton()
    {
        Rigidbody2D player = FindAnyObjectByType<Rigidbody2D>();

        // makes sure the player doesn't free fall and possibly clip
        if (player != null && player.CompareTag("Player"))
        {
            player.linearVelocity = Vector2.zero;
        }


        destination.Go();
    }
}
