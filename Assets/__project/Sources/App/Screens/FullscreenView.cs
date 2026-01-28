using UnityEngine;
using UnityEngine.UI;

public class FullscreenView : MenuScreen, IPopupScreen {
    [SerializeField] private RawImage _fullscreen;
    
    public void Popup(Texture2D texture) {
        OnButtonClick<ReturnBackButton>(ButtonCommand.Create(() => Hide()));
        _fullscreen.texture = texture;
        _fullscreen.SetNativeSize();
        Show();
    }
}