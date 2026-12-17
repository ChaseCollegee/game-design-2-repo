using UnityEngine;
using System;

[CreateAssetMenu(fileName = "SlideShowManagerEventChannel", menuName = "ScriptableObjects/SlideShowManagerEventChannel", order = 1)]
public class SlideShowManagerEventChannel : ScriptableObject
{
    public event Action NextImageEvent;
    public event Action PreviousImageEvent;
    public event Action CloseSlideshowEvent;

    public void RaiseNextImageEvent()
    {
        NextImageEvent?.Invoke();
    }

    public void RaisePreviousImageEvent()
    {
        PreviousImageEvent?.Invoke();
    }

    public void RaiseCloseSlideshowEvent()
    {
        CloseSlideshowEvent?.Invoke();
    }
}
