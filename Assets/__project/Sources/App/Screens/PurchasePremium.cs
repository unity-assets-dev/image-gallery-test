using System;
using UnityEngine;
using UnityEngine.UI;

public class PurchasePremium : MenuScreen, IPopupScreen {
    
    [SerializeField] private OfferPayments _payments;
    [SerializeField] private Button _continueButton;
    
    private PaymentOffer _offer;

    public void Popup(PaymentOffer[] offers, Action<bool, PaymentOffer> onPurchaseSelect) {
        // TODO: Return user choice;
        OnButtonClick<ReturnBackButton>(ButtonCommand.Create(() => Choice(false)));
        OnButtonClick<PurchasePremiumButton>(ButtonCommand.Create(() => Choice(true)));
        
        OnButtonClick<RestorePurchaseButton>(ButtonCommand.Create(Links));
        OnButtonClick<PrivacyPolicyButton>(ButtonCommand.Create(Links));
        OnButtonClick<TermsServiceButton>(ButtonCommand.Create(Links));
        
        _continueButton.interactable = false;
        
        _payments.AddPayments(offers, (offer) => {
            _continueButton.interactable = true;
            _offer = offer;
        });
        Show();

        void Choice(bool purchase) {
            _payments.Dispose();
            Hide();
            onPurchaseSelect?.Invoke(purchase, _offer);
        }

        void Links() {
            Debug.Log("Bottom links callbacks");
        }
    }
}