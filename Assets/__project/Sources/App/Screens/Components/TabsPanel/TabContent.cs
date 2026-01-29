using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TabContent : MonoBehaviour {
    
    [SerializeField] private int _columns = 2;
    
    [SerializeField] private int _poolSize = 66;
    
    [SerializeField] private GalleryHandler _gallery;
    [SerializeField] private TabCell _cellPrefab;
    [SerializeField] private GridLayoutGroup _grid;

    private readonly HashSet<TabCell> _cells = new ();
    private GallerySortMode _currentSort;
    
    public UnityEvent OnUpdateSortingMode;
    private Action<Texture2D, bool> _onSelectImage;

    private void OnValidate() => _grid ??=  GetComponent<GridLayoutGroup>();

    public void StartGallery(int columns, Action<Texture2D, bool> onSelectImage) {
        _onSelectImage = onSelectImage;
        _columns = columns;
        
        var rectTransform = GetComponent<RectTransform>();
        var cellSize = ((RectTransform)rectTransform.root).rect.width;
        cellSize = cellSize - (_grid.padding.right + _grid.padding.left) - (_grid.spacing.x * _columns);
        cellSize /= _columns;
        _grid.cellSize = new Vector2(cellSize, cellSize);
        
        SpawnGallery();

        SortBy(GallerySortMode.All);
    }

    private void SpawnGallery() {
        for(var i = 1; i <= _poolSize; i++) {
            var cell = Instantiate(_cellPrefab, _cellPrefab.transform.parent);
            cell.OnClick += OnCellClicked;
            cell.Assign(i, _gallery);
            _cells.Add(cell);
        }
    }

    private void OnCellClicked(TabCell cell, bool premiumSelection) => _onSelectImage?.Invoke(cell.Image, premiumSelection);

    public void SortBy(GallerySortMode mode) {
        if(_currentSort == mode) return;
        
        _currentSort = mode;
        var mark = 0;
        var allMode = mode == GallerySortMode.All;
        
        _cells.EachNonAlloc(cell => {
            
            var active = allMode ||
                      mode == GallerySortMode.Odd && cell.Index % 2 == 0 ||
                      mode == GallerySortMode.Even && cell.Index % 2 == 1;
            cell.OnActive(active);
            
            if (active) {
                cell.OnPremiumMark(++mark % 4 == 0);
            }
        });
        
        OnUpdateSortingMode?.Invoke();
    }

    public void CheckVisibility(RectTransform rect) => _cells.EachNonAlloc(c => c.CheckDisplayState(rect));

    public void Dispose() {
        _cells.Each(cell => {
            _cells.Remove(cell);
            cell.OnClick -= OnCellClicked;
            Destroy(cell.gameObject);
        });
    }
}

