using System;
using System.Collections.Generic;
using UnityEngine;

public struct PaymentOffer {
    public string period;
    public float price;
    public float discount;
}

public class OfferPayments : MonoBehaviour {
    [SerializeField] private OfferPaymentItem _paymentPrefab;

    private readonly HashSet<OfferPaymentItem> _items = new();

    public void AddPayments(PaymentOffer[] offers, Action<PaymentOffer> onSelected) {
        offers.EachNonAlloc(offer => {
            var instance = Instantiate(_paymentPrefab, _paymentPrefab.transform.parent);
            instance.AssignPayment(offer);
            instance.OnSelect.AddListener(() => {
                onSelected?.Invoke(offer);
                SetSelected(instance);
            });
            instance.gameObject.SetActive(true);
            _items.Add(instance);
        });

        void SetSelected(OfferPaymentItem item) {
            _items.EachNonAlloc(target => {
                target.SetSelectedState(target == item);
            });
        }
    }

    public void Dispose() {
        _items.Each(item => {
            item.OnSelect.RemoveAllListeners();
            _items.Remove(item);
            Destroy(item.gameObject);
        });
    }

}