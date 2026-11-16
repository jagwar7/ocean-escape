using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResetManager : MonoBehaviour
{
    public static ResetManager Instance { get; private set; }
    private readonly List<IResettable> _resettables = new List<IResettable>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Register(IResettable resettable)
    {
        if (resettable != null && !_resettables.Contains(resettable))
        {
            _resettables.Add(resettable);
        }
    }

    public void Unregister(IResettable resettable)
    {
        _resettables.Remove(resettable);
    }

    public void ResetAll()
    {
        
        var allSceneResettables = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .OfType<IResettable>();

        foreach (var r in allSceneResettables)
        {
            if (!_resettables.Contains(r))
            {
                _resettables.Add(r);
            }
        }

        _resettables.RemoveAll(r => r == null || (r is Object unityObj && unityObj == null));

        var ordered = _resettables.OrderBy(r => r.ResetPriority).ToList();
        Debug.Log($"[ResetManager] Resetting {ordered.Count} objects...");

        foreach (var item in ordered)
        {
            item.ResetState();
        }

        EventBus.Broadcast(new OnGameReset());
    }
}