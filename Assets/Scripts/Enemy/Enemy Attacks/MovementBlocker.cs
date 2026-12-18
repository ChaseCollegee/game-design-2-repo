using System;
using System.Collections.Generic;
using UnityEngine;

public class MovementBlocker : MonoBehaviour
{
    private readonly HashSet<object> sources = new HashSet<object>();

    public bool IsBlocked => sources.Count > 0;
    public event Action<bool> BlockedChanged;

    public void Block(object source)
    {
        if (sources.Add(source) && sources.Count == 1)
            BlockedChanged?.Invoke(true);
    }

    public void Unblock(object source)
    {
        if (sources.Remove(source) && sources.Count == 0)
            BlockedChanged?.Invoke(false);
    }
}