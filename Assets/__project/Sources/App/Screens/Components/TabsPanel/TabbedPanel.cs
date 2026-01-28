using UnityEngine;

public class TabbedPanel : MonoBehaviour {
    [SerializeField] private TabContent _tabContent;
    [SerializeField] private TabHandler[] _tabs;

    private void OnValidate() {
        _tabs = GetComponentsInChildren<TabHandler>();
    }

    private void OnEnable() {
        
        var rectTransform = GetComponent<RectTransform>();
        var cellSize = ((RectTransform)rectTransform.root).rect.width - 4;
        cellSize /= _tabs.Length;
        
        _tabs.EachNonAlloc(tab => {
            tab.OnSelect.AddListener(SetSelected);
            tab.SetSize(cellSize);
        });

        SetSelected(_tabs[0]);
        
        void SetSelected(TabHandler tab) {
            if (tab == null) return;
            
            _tabs.EachNonAlloc(target => target.SetState(target == tab));
            tab.OnActivate(_tabContent);
        }
    }

    private void OnDisable() {
        _tabs.EachNonAlloc(tab => tab.OnSelect.RemoveAllListeners());
    }
}