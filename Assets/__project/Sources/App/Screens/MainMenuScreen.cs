using System;
using UnityEngine;

public class MainMenuScreen : MenuScreen {
    [SerializeField] private TabContent _galleryPanel;

    public void DisplayGallery(Action<Texture2D, bool> onSelectImage) {
        _galleryPanel.StartGallery(onSelectImage);
    }

    public void Dispose() {
        _galleryPanel.Dispose();
    }
}