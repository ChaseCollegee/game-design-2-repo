using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Interaction Notifier", menuName = "Interactions/Interaction Notifier")]
public class InteractionNotifierSO : ScriptableObject
{
    public event Action onDisableInteractNotification;

    public void DisableInteractNotification()
    {
        onDisableInteractNotification?.Invoke();
    }
}
