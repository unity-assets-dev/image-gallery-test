using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PurchaseOfferItem : MonoBehaviour {
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _textField;
    
    [SerializeField, OnValueChanged(nameof(UpdateContent))] private Sprite _iconSource;
    [SerializeField, TextArea, OnValueChanged(nameof(UpdateContent))] private string _textSource;

    private void UpdateContent() {
        _icon.sprite = _iconSource;
        _textField.text = _textSource;
    }
}
