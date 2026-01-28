using UnityEngine;
using UnityEngine.UI;

public class PageIndexer : MonoBehaviour {
    
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _active;
    [SerializeField] private Sprite _nonactive;
    
    public void SetState(bool active) {
        _icon.sprite = active ? _active : _nonactive;
    }
}