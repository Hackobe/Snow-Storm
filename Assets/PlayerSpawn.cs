using UnityEngine;
using Unity.XR.CoreUtils;

public class VRSpawnPoint : MonoBehaviour
{
    public XROrigin xrOrigin;
    public Transform spawnPoint;

    void Start()
    {
        xrOrigin.MoveCameraToWorldLocation(spawnPoint.position);
        xrOrigin.transform.rotation = spawnPoint.rotation;
    }
}