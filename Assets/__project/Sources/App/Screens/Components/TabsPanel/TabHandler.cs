using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum GallerySortMode { None, All, Odd, Even }

public class TabHandler : MonoBehaviour, IPointerClickHandler {
    
    [SerializeField] private GallerySortMode _mode;
    [SerializeField] private string _name;
    [SerializeField] private TMP_Text _titleField;
    [SerializeField] private Image _selection;

    [SerializeField] private Color _deselectedColor = Color.white;
    [SerializeField] private Color _selectedColor = Color.white;
    
    public UnityEvent<TabHandler> OnSelect = new();

    private void OnValidate() => name = $"[Tab:{_mode.ToString()}]";

    public void SetState(bool selected) {
        var color = selected ? _selectedColor : _deselectedColor;
        
        _titleField.color = selected? color: Color.black;
        _titleField.text = _name;
        _selection.color = color;
    }

    public void OnActivate(TabContent content) => content.SortBy(_mode);

    public void OnPointerClick(PointerEventData e) => OnSelect?.Invoke(this);

    public void SetSize(float cellSize) {
        var rectTransform = GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(cellSize, rectTransform.sizeDelta.y);
    }
}
