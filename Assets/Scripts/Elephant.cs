using UnityEngine;

public class Elephant : Animal
{
    protected override void Start()
    {
        base.Start();
        edibleQuantityPerHunger = 2;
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

    protected override bool IsZoneAllowed(FoodZoneBase zone)
    {
        return zone is FruitZone || zone is PlantZone;
    }

}
