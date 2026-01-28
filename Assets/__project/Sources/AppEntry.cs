using System;
using System.Linq;
using UnityEngine;
using Zenject;

public class AppEntry : MonoBehaviour, IInitializable, IAppStates {
    
    private AppClient _client;
    private Action _focusChanged;
    private IPopupScreen[] _screens;

    [Inject]
    private void Construct(AppClient client, IPopupScreen[] screens) {
        _screens = screens;
        _client = client;
    }
    
    public void Initialize() {
        _client.Start();        
    }

    private void OnApplicationFocus(bool hasFocus) {
        if(hasFocus)
            _focusChanged?.Invoke();
    }

    private void OnApplicationQuit() {
        _client.Stop();
    }

    public void ChangeState<TState>() where TState : class, IScreenState => _client.Change<TState>();

    private bool TryGetScreen<TScreen>(out TScreen screen) where TScreen : class, IPopupScreen {
        screen = _screens.OfType<TScreen>().FirstOrDefault();
        return screen != null;
    }
    
    public TScreen ShowPopup<TScreen>() where TScreen : class, IPopupScreen {
        if (TryGetScreen<TScreen>(out var screen)) {
            return screen as TScreen;
        }
        return null;
    }

    public void ReturnBack() => _client.ReturnBack();

}
