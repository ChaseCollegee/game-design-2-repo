using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitioner : MonoBehaviour
{
    public SpawnPointID spawnPointToSpawnIn;
    public TeleporterID teleporterID;

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(teleporterID.desiredScene, LoadSceneMode.Single);

        }
    }
}
