using System.Collections.Generic;
using UnityEngine;

public class PaginationIndexer : MonoBehaviour {
    [SerializeField] private PageIndexer _pagePrefab;

    private readonly List<PageIndexer> _pages = new();
    
    public void DisplayIndex(int index, int count) {
        if(count != _pages.Count) {
            UpdatePageCount(count);
        }

        for (var i = 0; i < _pages.Count; i++) {
            _pages[i].SetState(index == i);
        }
    }

    private void UpdatePageCount(int count) {
        if (count < _pages.Count) {
            for (var i = 0; i < count - _pages.Count; i++) {
                var page = _pages[0];
                _pages.RemoveAt(0);
                Destroy(page.gameObject);
            }

            return;
        }

        for (var i = 0; i < count; i++) {
            var instance = Instantiate(_pagePrefab, _pagePrefab.transform.parent);
            instance.gameObject.SetActive(true);
            _pages.Add(instance);
        }
    }
}