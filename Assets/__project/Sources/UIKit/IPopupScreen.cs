using System;

public interface IPopupScreen {
    void Show(Action complete);
    void Hide(Action complete);
}
