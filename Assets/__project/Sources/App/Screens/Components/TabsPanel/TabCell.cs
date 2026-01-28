using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class TabCell : MonoBehaviour, IPreloadTarget, IPointerClickHandler {
    [SerializeField, HideInInspector] private CanvasGroup _group;
    
    [SerializeField] private RawImage _previewIcon;
    [SerializeField] private Texture2D _imageNotFound;
    [SerializeField] private GameObject _premiumPurchase;
    
    private IRemoteCommands _remoteHolder;
    private bool _visible;
    private RectTransform _rectTransform;

    public int Index { get; private set; }
    public Texture2D Image => (Texture2D)_previewIcon.texture;

    public event Action<TabCell, bool> OnClick;

    private void OnValidate() => _group = GetComponent<CanvasGroup>();

    public void Assign(int index, IRemoteCommands onRequest) {
        _rectTransform = GetComponent<RectTransform>();
        _remoteHolder = onRequest;
        Index = index;
        gameObject.SetActive(true);
    }

    public void OnActive(bool active) => gameObject.SetActive(active);

    public void OnPremiumMark(bool marked) => _premiumPurchase.SetActive(marked);

    public void Wait() => _group.alpha = 0;

    public void SetImage(Texture2D texture) {
        _previewIcon.texture = texture;
        _group.DOFade(1, 1);
    }

    public void ImageNotFound() => SetImage(_imageNotFound);

    public void CheckDisplayState(RectTransform rect) {
        if (!_visible && InsideRect(rect)) {
            _visible = true;
            
            _remoteHolder.Get(Index.ToString(), this);
        }
    }

    private bool InsideRect(RectTransform rect) => rect.Intersects(_rectTransform);
    
    public void OnPointerClick(PointerEventData _) => OnClick?.Invoke(this, _premiumPurchase.activeSelf);
}