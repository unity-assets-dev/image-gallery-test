using UnityEngine;
using UnityEngine.UI;

public class ScrollHandler : MonoBehaviour {
    
    [SerializeField] private ScrollRect _scroll;
    [SerializeField] private TabContent _content;

    private void OnEnable() {
        _scroll.onValueChanged.AddListener(OnScrollRectChanged);
        _content.OnUpdateSortingMode.AddListener(() => {
            _scroll.verticalNormalizedPosition = 1;
            _content.CheckVisibility(_scroll.viewport);
        });
        OnScrollRectChanged(Vector2.zero);
    }

    private void OnScrollRectChanged(Vector2 _) {
        _content.CheckVisibility(_scroll.viewport);
    }

    private void OnDisable() {
        _content.OnUpdateSortingMode.RemoveAllListeners();
        _scroll.onValueChanged.RemoveListener(OnScrollRectChanged);
    }
}