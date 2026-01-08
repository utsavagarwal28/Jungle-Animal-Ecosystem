using UnityEngine;

public class DangerZone : MonoBehaviour
{
    private SphereCollider sphere;
    private float radius;

    public static DangerZone Instance;

    private void Awake()
    {
        #region Instance
        if (Instance == null)
        {
            Instance = this;
        }
        #endregion

        sphere = GetComponent<SphereCollider>();
        radius = ColliderUtils.GetWorldRadius(sphere);
    }
    public bool IsNearOrInside(Vector3 pos, float maxNearDistance = 0)
    {
        return Vector3.Distance(pos, transform.position) <= radius + maxNearDistance;
    }

    public Vector3 GetRandomPoint()
    {
        Vector3 pos = transform.position + Random.onUnitSphere * radius;
        return new Vector3(pos.x, 0, pos.z);
    }
}
