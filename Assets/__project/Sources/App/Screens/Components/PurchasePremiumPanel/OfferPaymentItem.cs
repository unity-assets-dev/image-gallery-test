using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OfferPaymentItem : MonoBehaviour, IPointerClickHandler {
    [SerializeField] private Image _checked;
    [SerializeField] private TMP_Text _valueField;
    [SerializeField] private TMP_Text _discountField;
    
    [SerializeField] private Sprite _checkedSprite;
    [SerializeField] private Sprite _uncheckedSprite;
    
    [SerializeField] private Color _checkedColor;
    [SerializeField] private Color _uncheckedColor;
    
    [SerializeField] private Color _discountCheckedColor;
    [SerializeField] private Color _discountUncheckedColor;
    
    public UnityEvent OnSelect;
    
    public void AssignPayment(PaymentOffer offer) {
        _valueField.text = $"{offer.price:C2} /{offer.period}";
        _discountField.gameObject.SetActive(offer.discount > 0);
        _discountField.text = $"(save {offer.discount}% per day)";
    }

    public void OnPointerClick(PointerEventData _) => OnSelect?.Invoke();

    public void SetSelectedState(bool selected) {
        _checked.sprite = selected ? _checkedSprite : _uncheckedSprite;
        _valueField.color = selected ? _checkedColor : _uncheckedColor;
        _discountField.color = selected ? _discountCheckedColor : _discountUncheckedColor;
    }
}
