using UnityEngine;
using Niantic.Lightship.AR.WorldPositioning;
using Niantic.Lightship.AR.XRSubsystems;
using TMPro;

public class NavigationOneObject : MonoBehaviour
{
    [Header("Koordinat Tujuan")]
    public double latitude;
    public double longitude;

    [Header("Referensi WPS")]
    public ARWorldPositioningManager positioningManager;
    public ARWorldPositioningObjectHelper objectHelper;

    [Header("Object")]
    public GameObject arrowObject;
    public GameObject targetObject;

    [Header("Pengaturan")]
    public float showDistance = 50f;
    public float reachDistance = 2f;
    public float arrowDistance = 2f;

    public TextMeshProUGUI angka;

    private bool isPlaced = false;
    private bool isWPSReadyLogged = false;

    void OnEnable()
    {
        isPlaced = false;
        isWPSReadyLogged = false;

        if (targetObject != null)
        {
            targetObject.SetActive(false);

            targetObject.transform.position =
                Vector3.zero;

            targetObject.transform.rotation =
                Quaternion.identity;
        }

        if (arrowObject != null)
        {
            arrowObject.SetActive(true);

            arrowObject.transform.position =
                Vector3.zero;

            arrowObject.transform.rotation =
                Quaternion.identity;
        }
    }

    void Start()
    {
        if (targetObject != null)
            targetObject.SetActive(false);
    }

    void Update()
    {
        if (positioningManager == null ||
           objectHelper == null)
            return;

        if (arrowObject == null ||
           targetObject == null)
            return;

        if (positioningManager.Status
            != WorldPositioningStatus.Available)
            return;

        if (!isWPSReadyLogged)
        {
            Debug.Log("WPS siap");
            isWPSReadyLogged = true;
        }

        if (!isPlaced)
        {
            Debug.Log("Spawn target baru");

            objectHelper.AddOrUpdateObject(
                targetObject,
                latitude,
                longitude,
                0,
                Quaternion.identity
            );

            isPlaced = true;
        }

        if (Camera.main == null)
        {
            Debug.Log("Camera belum siap");
            return;
        }

        Transform cam = Camera.main.transform;

        arrowObject.transform.position =
            cam.position +
            cam.forward * arrowDistance;

        Vector3 dir =
            targetObject.transform.position -
            cam.position;

        dir.y = 0;

        if(targetObject.transform.position == Vector3.zero)
        {
            Debug.Log("Target belum spawn");
            return;
        }

        float distance =
            Vector3.Distance(
                cam.position,
                targetObject.transform.position
            );

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion rot =
                Quaternion.LookRotation(dir);

            rot *= Quaternion.Euler(0, -90, 0);

            arrowObject.transform.rotation =
                Quaternion.Slerp(
                    arrowObject.transform.rotation,
                    rot,
                    Time.deltaTime * 8f
                );
        }

        targetObject.SetActive(
            distance <= showDistance
        );

        if (distance <= reachDistance)
        {
            arrowObject.SetActive(false);
        }

        if (angka != null)
        {
            angka.text =
            distance.ToString("F1") + " m";
        }
    }

    void OnDisable()
    {
        isPlaced = false;
        isWPSReadyLogged = false;
    }
}