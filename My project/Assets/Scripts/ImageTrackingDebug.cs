using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ImageTrackingDebug : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager manager;

    void OnEnable()
    {
        var lib = manager.referenceLibrary;
        Debug.Log($"[AR] Library: {(lib == null ? "NULL!" : lib.count + " images")}, enabled={manager.enabled}");
        Debug.Log($"[AR] Session state: {ARSession.state}");
        manager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable() => manager.trackablesChanged.RemoveListener(OnChanged);

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added)
            Debug.Log($"[AR] ADDED: {img.referenceImage.name}, state={img.trackingState}");
        foreach (var img in args.updated)
            Debug.Log($"[AR] UPDATED: {img.referenceImage.name}, state={img.trackingState}");
        foreach (var kv in args.removed)
            Debug.Log($"[AR] REMOVED: {kv.Value.referenceImage.name}");
    }
}