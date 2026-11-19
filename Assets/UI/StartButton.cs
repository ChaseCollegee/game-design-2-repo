using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public string desiredScene;

    public void PressStartButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(desiredScene, LoadSceneMode.Single);
    }
}
