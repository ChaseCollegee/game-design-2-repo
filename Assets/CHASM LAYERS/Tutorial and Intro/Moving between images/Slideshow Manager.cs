using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SlideshowManager : MonoBehaviour
{
    public SlideShowManagerEventChannel slideShowManagerEventChannel;
    public List<Sprite> images;
    public Image displayImage;
    public int currentImageIndex = 0;

    void OnEnable()
    {
        slideShowManagerEventChannel.NextImageEvent += NextImage;
        slideShowManagerEventChannel.PreviousImageEvent += PreviousImage;
        slideShowManagerEventChannel.CloseSlideshowEvent += CloseSlideshow;
    }

    void OnDisable()
    {
        slideShowManagerEventChannel.NextImageEvent -= NextImage;
        slideShowManagerEventChannel.PreviousImageEvent -= PreviousImage;
        slideShowManagerEventChannel.CloseSlideshowEvent -= CloseSlideshow;
    }

    public void NextImage()
    {
        if (images.Count == 0) return;
        if (currentImageIndex >= images.Count - 1) return; // doesnt go past the last image
        if (displayImage.sprite == images[images.Count - 1]) return;
        
        displayImage.sprite = images[currentImageIndex + 1];
        currentImageIndex++;
    }

    public void PreviousImage()
    {
        if (images.Count == 0) return;
        if (currentImageIndex <= 0) return; // doesnt go past the first image
        if (displayImage.sprite == images[0]) return;

        displayImage.sprite = images[currentImageIndex - 1];
        currentImageIndex--;
    }

    public void CloseSlideshow()
    {
        gameObject.SetActive(false);
    }


}
