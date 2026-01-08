using UnityEngine;

public class Lion : Animal
{
    [Header("Lion Variables")]
    public Transform target;

    protected override void Start()
    {
        base.Start();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override bool IsZoneAllowed(FoodZoneBase zone)
    {
        return zone is null;
    }

}
