using UnityEngine;
using System;

[CreateAssetMenu(fileName = "GameSettings", menuName = "ScriptableObjects/GameSettings", order = 1)]
public class GameSettings : ScriptableObject
{
    public event Action OnOpenOrCloseSettings;

    public void OpenOrCloseSettings()
    {
        OnOpenOrCloseSettings?.Invoke();
    }

    
}
