using System.Collections.Generic;
using UnityEngine;

public class BannerPages : MonoBehaviour {
    
    [SerializeField] private float _autoFlipTimer = 5;
    [SerializeField] private PageHandler[] _pages;
    [SerializeField] private PaginationIndexer _indexer;
    
    private readonly List<PageHandler> _order = new();
    private PageHandler _page;
    private PageHandler _nextPage;

    private void OnValidate() => _pages = GetComponentsInChildren<PageHandler>();

    private void OnEnable() {
        _pages.EachNonAlloc(page => {
            page.OnChangeDirection.AddListener(OnDirectionChanged);
            page.OnFlip.AddListener(OnPageFlipped);
            
            _order.Add(page);
        });
        
        _page = _pages[^1];
        _page.Activate(_autoFlipTimer);
        _indexer.DisplayIndex(_order.IndexOf(_page), _order.Count);
    }
    
    private PageHandler GetNextPageIndex(int direction) {
        
        var index = _order.IndexOf(_page);
        var nextIndex = index + direction;
        
        nextIndex = nextIndex < 0? _order.Count - 1 : nextIndex >= _order.Count ? 0 : nextIndex;
        return _order[nextIndex];
    }
    

    private void OnDirectionChanged(int direction) {
        _nextPage = GetNextPageIndex(direction);
        _nextPage.transform.SetSiblingIndex(_order.Count - 2);
    }

    private void OnPageFlipped() {
        _page.transform.SetSiblingIndex(0);
        _page = _nextPage;
        _page.Activate(_autoFlipTimer);
        _indexer.DisplayIndex(_order.IndexOf(_page), _order.Count);
    }

    private void OnDisable() {
        _pages.EachNonAlloc(page => {
            page.OnChangeDirection.RemoveAllListeners();
            page.OnFlip.RemoveAllListeners();
        });
    }
}