using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

//add atributes to automaticall throwing AR raycast manager
public class ARPlaceCube : MonoBehaviour
{
    [SerializeField] private ARRaycastManager _raycastManager;

    private bool _isPlacing = false;

    private void Start()
    {
        
    }

    private void Update()
    {
        if (!_raycastManager)
        {
            Debug.LogWarning("AR Raycast Manager is not assigned! Return...");
            return;
        }

        if ((Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began || Input.GetMouseButtonDown(0)) && !_isPlacing) // TODO: rewrite it with New Input System; place editor testing in if_editor
        {
            _isPlacing = true;
            if (Input.touchCount > 0)
                PlaceObject(Input.GetTouch(0).position);
            else
                PlaceObject(Input.mousePosition);
        }
    }

    private void PlaceObject(Vector2 touchPosition)
    {
        List<ARRaycastHit> rayHits = new List<ARRaycastHit>(10); //what num of precooked slots should I set up
        _raycastManager.Raycast(touchPosition, rayHits, TrackableType.AllTypes);

        if (rayHits.Count > 0)
        {
            Vector3 hitPosition = rayHits[0].pose.position;
            Quaternion hitRotation = rayHits[0].pose.rotation;
            Instantiate(_raycastManager.raycastPrefab, hitPosition, hitRotation); //I don't like instantiating, but seems this is the only possible choice, unless...
        }

        StartCoroutine(SetIsPlacingToFalseWithDelay());
    }

    private IEnumerator SetIsPlacingToFalseWithDelay() //looks like a костыль
    {
        yield return new WaitForSeconds(0.25f);
        _isPlacing = false;
    }
}
