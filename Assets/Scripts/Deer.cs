using UnityEngine;

public class Deer : Animal
{
    public Lion hunter;

    protected override void Start()
    {
        base.Start();
        capsuleCollider = GetComponent<CapsuleCollider>();
        activityStateChangeEvent.AddListener(ManageActivity);
    }

    protected override void Update()
    {
        base.Update();
        switch (activityState)
        {
            case ActivityState.Wander:
                WanderHerbivore();
                break;
            case ActivityState.Patrol:
                PatrolHerbivore();
                break;
        }
    }
    void ManageActivity()
    {
        switch (activityState)
        {
            case ActivityState.Wander:
                navMeshAgent.SetDestination(transform.position);
                break;
            case ActivityState.Patrol:
                navMeshAgent.SetDestination(transform.position);
                break;
        }
    }

    private void DetectEnemy()
    {
        if (activityState != ActivityState.Sleep)
        {

        }
    }

    protected override bool IsZoneAllowed(FoodZoneBase zone)
    {
        return zone is GrassZone || zone is PlantZone;
    }

    private void Flee()
    {
        if (hunter != null)
        {

        }
    }

}
