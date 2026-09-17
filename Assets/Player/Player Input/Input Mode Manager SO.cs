using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "InputModeManagerSO", menuName = "InputModeManagerSO")]
public class InputModeManagerSO : ScriptableObject
{
    public Func<string, InputModeManager.Claim> OnAcquireMap;
    public event Action<InputModeManager.Claim> OnReleaseMap;
    public InputModeManager.Claim AcquireMap(string map)
    {
        InputModeManager.Claim claim = OnAcquireMap.Invoke(map);
        return claim;
    } 

    public void ReleaseMap(InputModeManager.Claim claim)
    {
        OnReleaseMap.Invoke(claim);
    }
}

