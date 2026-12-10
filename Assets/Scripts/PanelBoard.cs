using UnityEngine;
using UnityEngine.Events;

public class PanelBoard : MonoBehaviour
{
    public WoodPanel[] panels;
    public UnityEvent onAllRemoved; // hook up a door, a hidden item, etc.

    int removedCount;

    void Start()
    {
        foreach (var p in panels) p.Removed += OnPanelRemoved;
    }

    void OnDestroy()
    {
        foreach (var p in panels)
            if (p != null) p.Removed -= OnPanelRemoved;
    }

    void OnPanelRemoved(WoodPanel p)
    {
        removedCount++;
        if (removedCount >= panels.Length) onAllRemoved?.Invoke();
    }
}