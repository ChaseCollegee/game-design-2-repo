using UnityEngine;

public class EnableOrDisableWhenClicked : MonoBehaviour
{
    public GameObject objectToBeEnabledOrDisabled;

    public void ButtonClicked()
    {
        if (objectToBeEnabledOrDisabled != null)
        {
            objectToBeEnabledOrDisabled.SetActive(!objectToBeEnabledOrDisabled.activeSelf);
        }
    }
}
