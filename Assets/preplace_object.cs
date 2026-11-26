using Niantic.Lightship.AR.WorldPositioning;
using Niantic.Lightship.AR.XRSubsystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Preplace_Object : MonoBehaviour
{
    [SerializeField] private List<GameObject> _possibleObjectsToPlace = new();
    [SerializeField] private List<LatLong> _latLong = new();

    [SerializeField] private ARWorldPositioningManager _positioningManager;
    [SerializeField] private ARWorldPositioningObjectHelper _objectHelper;

    [SerializeField] private float startDelay = 3f;
    [SerializeField] private float maxGpsAccuracy = 25f;

    private readonly List<GameObject> instantiatedObjects = new();

    IEnumerator Start()
    {
        Debug.Log("Mulai AR");

        // reset WPS
        _positioningManager.enabled = false;

        yield return null;

        _positioningManager.enabled = true;

        yield return new WaitForSeconds(1f);

        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();

            yield return new WaitForSeconds(2f);
        }

        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("GPS tidak aktif");
            yield break;
        }

        Input.location.Start();

        int timeout = 10;

        while (
            Input.location.status ==
            LocationServiceStatus.Initializing
            && timeout > 0)
        {
            timeout--;

            yield return new WaitForSeconds(1);
        }

        if (Input.location.status !=
           LocationServiceStatus.Running)
        {
            Debug.Log("GPS gagal");

            yield break;
        }

        timeout = 15;

        while (_positioningManager.Status != WorldPositioningStatus.Available&& timeout > 0)
        {
            Debug.Log(
            "WPS:" + _positioningManager.Status);

            timeout--;

            yield return new WaitForSeconds(1);
        }

        if (_positioningManager.Status !=
            WorldPositioningStatus.Available)
        {
            Debug.Log("WPS timeout");

            yield break;
        }

        Debug.Log("WPS siap");

        yield return new WaitForSeconds(startDelay);

        var gps = Input.location.lastData;

        if (gps.horizontalAccuracy >
           maxGpsAccuracy)
        {
            Debug.Log("GPS tidak akurat");

            yield break;
        }

        for (int i = 0; i < _latLong.Count; i++)
        {
            var gpsCoord = _latLong[i];

            GameObject newObject =
            Instantiate(
            _possibleObjectsToPlace[
            i % _possibleObjectsToPlace.Count]);

            instantiatedObjects.Add(
            newObject);

            _objectHelper.AddOrUpdateObject(
                newObject,
                gpsCoord.latitude,
                gpsCoord.longitude,
                0,
                Quaternion.identity
            );
        }

        _positioningManager.OnStatusChanged += OnStatusChanged;
    }

    private void OnStatusChanged(WorldPositioningStatus status)
    {
        Debug.Log("Status berubah ke : " + status);
    }

    private void OnDestroy()
    {
        Debug.Log("Membersihkan AR");

        // lepas event
        if (_positioningManager != null)
        {
            _positioningManager.OnStatusChanged -= OnStatusChanged;

            _positioningManager.enabled = false;
        }

        // hapus object yang pernah spawn
        foreach (GameObject obj in instantiatedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        instantiatedObjects.Clear();

        // stop GPS
        if (Input.location.status ==
            LocationServiceStatus.Running)
        {
            Input.location.Stop();
        }

        Resources.UnloadUnusedAssets();

        System.GC.Collect();
    }
}

[System.Serializable]
public struct LatLong
{
    public double latitude;
    public double longitude;
}