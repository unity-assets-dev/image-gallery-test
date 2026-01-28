using System;
using UnityEngine;

public class MainMenuState : ScreenState<MainMenuScreen>, IScreenState {

    public MainMenuState(IPresenter[] presenters, MainMenuScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(MainMenuState))]
public class MainMenuPresenter : IPresenter {

    private readonly MainMenuScreen _screen;
    private readonly Action<Texture2D, bool> _displayFullscreenCommand;

    private readonly PaymentOffer[] _offers = {
        new PaymentOffer() { discount = 0, period = "Week", price = 699 },
        new PaymentOffer() { discount = 50, period = "Month", price = 1490 },
        new PaymentOffer() { discount = 90, period = "Year", price = 3890 },
    };
    
    public MainMenuPresenter(IAppStates states, MainMenuScreen screen) {
        _screen = screen;

        _displayFullscreenCommand = (texture, premiumSelection) => {
            if (!premiumSelection) {
                states.ShowPopup<FullscreenView>().Popup(texture);
                return;
            }
            
            states.ShowPopup<PurchasePremium>().Popup(_offers, (purchase, offer) => {
                // TODO: Is purchase, than redirect to payment screen;
            });
        };
    }
    
    public void Enter() {
        _screen.DisplayGallery(_displayFullscreenCommand);
    }

    public void Exit() {
        _screen.Dispose();
    }

}

