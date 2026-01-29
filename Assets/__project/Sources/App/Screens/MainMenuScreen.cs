using System;
using UnityEngine;

public class MainMenuScreen : MenuScreen {
    [SerializeField] private TabContent _galleryPanel;

    public void DisplayGallery(Action<Texture2D, bool> onSelectImage) {
        var aspectRatio = (float)Screen.width / Screen.height;
        var columns = aspectRatio >= .6f? 3: 2;
        
        _galleryPanel.StartGallery(columns, onSelectImage);
    }


    public void Dispose() {
        _galleryPanel.Dispose();
    }
}