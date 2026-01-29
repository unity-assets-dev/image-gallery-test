using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]

public class PageHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
    [SerializeField] private CanvasGroup _group;
    private RectTransform _rectTransform;
    private Vector3 _dragPosition;
    private Vector3 _dragStart;
    
    private float _width;
    private int _direction;
    private bool _onTimer;
    private float _timer;

    [HideInInspector] public UnityEvent<int> OnChangeDirection;
    [HideInInspector] public UnityEvent OnFlip;
    
    private float _lastTimer;

    private void OnValidate() => _group = GetComponent<CanvasGroup>();

    private void Start() {
        _rectTransform = GetComponent<RectTransform>();
        _width = _rectTransform.rect.width;
        _dragStart = _rectTransform.position;
    }

    private void UpdateDirection(Vector3 offset) {
        var direction = (int)Mathf.Sign(offset.x);
        
        if (direction != 0 && direction != _direction) {
            _direction = direction;
            OnChangeDirection?.Invoke(Mathf.RoundToInt(_direction));
        }
    }

    private void Update() {
        if (_onTimer && (_timer -= Time.deltaTime) <= 0) {
            OnChangeDirection?.Invoke(1);
            _onTimer = false;
            FlipToDirection(new Vector3(_dragStart.x + _width, _rectTransform.position.y, _rectTransform.position.z), true, 1);
        }
    }
    
    public void OnBeginDrag(PointerEventData e) {
        _onTimer = false;
        _timer = _lastTimer;
        
        _width = _rectTransform.rect.width;
        _dragStart = _rectTransform.position;
        
        _dragPosition = (Vector3)e.position - _rectTransform.position;
    }

    public void OnDrag(PointerEventData e) {
        _onTimer = false;
        
        var offset = _rectTransform.position - _dragStart;
        UpdateDirection(offset);
        
        var position = new Vector3(e.position.x - _dragPosition.x, _rectTransform.position.y, _rectTransform.position.z);
        _rectTransform.position = position;
    }
    
    public void OnEndDrag(PointerEventData _) {
        _timer = _lastTimer;
        
        var distance = Vector3.Distance(_rectTransform.position, _dragStart);
        var canFlip = distance >= _width * .5f;
        var target = canFlip ? 
            new Vector3(_dragStart.x + _width * _direction, _rectTransform.position.y, _rectTransform.position.z)
            : _dragStart;
        
        FlipToDirection(target, canFlip, .25f);
    }

    private void FlipToDirection(Vector3 target, bool canFlip, float time) {
        DOTween
            .Sequence()
            .Append(_rectTransform.DOMove(target, time))
            .Join(_group.DOFade(0, time))
            .AppendCallback(() => {
                _onTimer = true;
                if (canFlip) {
                    OnFlip?.Invoke();
                    _onTimer = false;
                }
            })
            .AppendInterval(0.1f)
            .Append(_rectTransform.DOMove(_dragStart, 0))
            .Join(_group.DOFade(1, 0))
            .Play();
    }

    public void Activate(float timer) {
        _lastTimer = timer;
        _timer = timer;
        _onTimer = true;
    }
}
