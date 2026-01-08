using UnityEngine;

public static class ColliderUtils
{
    /// <summary>
    /// Returns the world-space radius of a SphereCollider,
    /// correctly accounting for non-uniform scaling.
    /// </summary>
    public static float GetWorldRadius(SphereCollider sphere)
    {
        if (sphere == null)
        {
            Debug.LogError("SphereCollider is null.");
            return 0f;
        }

        // Unity scales sphere radius by the largest axis
        float maxScale = Mathf.Max(
            sphere.transform.lossyScale.x,
            sphere.transform.lossyScale.y,
            sphere.transform.lossyScale.z
        );

        return sphere.radius * maxScale;
    }
}
