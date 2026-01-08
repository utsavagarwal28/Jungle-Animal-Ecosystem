using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
public enum ActivityState { Sleep, Patrol, Wander, Chase, Eat, Flee, Return }
public enum FoodChainStatus { Predator, Prey, None }

public abstract class Animal : MonoBehaviour
{
    public int maxCount;
    public int startCount;

    [Header("Vitals")]
    public int maxEnergy;
    public int energy;
    public int maxHunger;
    public int hunger;

    [Header("Colliders")]
    public BoxCollider boxCollider;
    public CapsuleCollider capsuleCollider;

    [Header("Movement")]
    public int speed;
    public int maxRunSpeed;
    public int runSpeed;
    public NavMeshAgent navMeshAgent;

    [Header("States")]
    public ActivityState activityState;
    public ActivityState prevActivityState;
    public FoodChainStatus foodChainStatus;
    public UnityEvent activityStateChangeEvent;

    [Header("Food")]
    public List<FoodZoneBase> allowedFoodZones = new List<FoodZoneBase>();
    public int edibleQuantityPerHunger;
    public FoodZoneBase currentFoodZone;

    [Header("Zones")]
    public DangerZone dangerZone;

    [Header("Sleep")]
    public int minSleepHours;

    protected virtual void Start()
    {
        boxCollider = this.GetComponent<BoxCollider>();
        activityState = ActivityState.Sleep;
        navMeshAgent = this.GetComponent<NavMeshAgent>();
        energy = maxEnergy;
        hunger = (50 * maxHunger) / 100;

        prevActivityState = activityState;
        ResolveFoodZones();
        dangerZone = DangerZone.Instance;
    }


    protected virtual void Update()
    {
        switch (activityState)
        {
            case ActivityState.Sleep:

                break;
            case ActivityState.Patrol:

                break;
            case ActivityState.Wander:

                break;
            case ActivityState.Chase:

                break;
            case ActivityState.Eat:

                break;
            case ActivityState.Flee:

                break;
        }

        StateChanged();
        ConsumeHungerForEnergy();
        DieIfNoEnergyRemaining();
        UpdateRunSpeed();
        PreventRangeValue();
        UpdateNavMeshAgent();
    }

    #region Herbivores

    #region Herbivore FoodZone
    void ResolveFoodZones()
    {
        foreach (var zone in FoodZoneRegistry.GetAllZones())
        {
            if (IsZoneAllowed(zone))
            {
                allowedFoodZones.Add(zone);
            }
        }
    }

    FoodZoneBase GetCurrentZone()
    {
        foreach (var zone in allowedFoodZones)
            if (zone.IsInside(transform.position))
                return zone;

        return null;
    }

    protected abstract bool IsZoneAllowed(FoodZoneBase zone);
    #endregion

    protected void WanderHerbivore()
    {
        if (!navMeshAgent.hasPath || navMeshAgent.remainingDistance < 1f)
        {
            Vector3 point = GetSafeRandomPoint();
            navMeshAgent.SetDestination(point);
        }
    }

    protected void PatrolHerbivore()
    {
        if (!navMeshAgent.hasPath || navMeshAgent.remainingDistance < 1f)
        {
            currentFoodZone = GetCurrentZone();
            if (currentFoodZone != null)
            {
                if (currentFoodZone.hasEnoughFood)
                {
                    activityState = ActivityState.Eat;
                }
                else
                {
                    navMeshAgent.SetDestination(MoveToNextZone());
                }
            }
            else
            {
                navMeshAgent.SetDestination(allowedFoodZones[0].GetRandomPoint());
            }
        }

    }

    private Vector3 MoveToNextZone()
    {
        FoodZoneBase nextFoodZone;
        if (allowedFoodZones.Count == 0)
            return transform.position;
        else if (allowedFoodZones.Count == 1)
            nextFoodZone = currentFoodZone;

        else
        {
            do
                nextFoodZone = allowedFoodZones[Random.Range(0, allowedFoodZones.Count)];
            while (nextFoodZone == currentFoodZone);
        }

        return nextFoodZone.GetRandomPoint();

    }

    protected void EatHerbivore()
    {

    }

    #endregion

    #region Carnivores
    protected void WandererCarnivore()
    {
        if (!navMeshAgent.hasPath || navMeshAgent.remainingDistance < 1f)
        {
            Vector3 point = dangerZone.GetRandomPoint();
            navMeshAgent.SetDestination(point);
        }
    }

    protected void Patrol()
    {

    }
    #endregion


    #region Common
    protected IEnumerator Sleep()
    {
        int currentTime = GameClock.Instance.totalMinutes;
        int endTIme = currentTime + minSleepHours * 60;
        navMeshAgent.SetDestination(transform.position);
        while (energy < maxEnergy) { }

        currentTime = GameClock.Instance.totalMinutes;
        if (currentTime > endTIme)
        {
            if (hunger < maxHunger * 7.5f)
                activityState = ActivityState.Patrol;
            else
                activityState = ActivityState.Wander;
        }
        return null;
    }

    public void DieIfNoEnergyRemaining()
    {
        if (energy < GameClock.Instance.simulationMultiplier)
        {
            AnimalPool.Instance.Die(this);
        }
    }

    public void ResetValues()
    {
        activityState = ActivityState.Sleep;
        energy = maxEnergy;
        hunger = (50 * maxHunger) / 100;
        runSpeed = maxRunSpeed;
    }

    private Vector3 GetSafeRandomPoint()
    {
        Vector3 randomPoint = new Vector3(Random.Range(-50, 50), 0, Random.Range(-50, 50));

        if (!dangerZone.IsNearOrInside(randomPoint)
            && NavMesh.SamplePosition(randomPoint,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }

    protected void RegisterFoodZone(FoodZoneBase zone)
    {
        if (allowedFoodZones.Contains(zone))
            allowedFoodZones.Add(zone);
    }

    protected void StateChanged()
    {
        if (prevActivityState != activityState)
        {
            activityStateChangeEvent.Invoke();
            prevActivityState = activityState;
        }

    }
    protected void ConsumeHungerForEnergy()
    {
        int amount = maxEnergy / maxHunger;
        if (energy < maxEnergy && hunger > 0)
        {
            energy += amount * GameClock.Instance.simulationMultiplier;
            hunger -= GameClock.Instance.simulationMultiplier;
        }
    }
    protected void UpdateRunSpeed()
    {
        float energyPercent = Mathf.Clamp01((float)energy / maxEnergy);

        // Pre-calculate mid speed at 50%
        float midSpeed = speed + 0.5f * (maxRunSpeed - speed);

        if (energyPercent >= 0.5f)
        {
            // 50% → 100%
            float t = (energyPercent - 0.5f) / 0.5f;
            runSpeed = Mathf.RoundToInt(
                Mathf.Lerp(midSpeed, maxRunSpeed, t)
            );
        }
        else if (energyPercent >= 0.25f)
        {
            // 25% → 50%
            float t = (energyPercent - 0.25f) / 0.25f;
            runSpeed = Mathf.RoundToInt(
                Mathf.Lerp(speed, midSpeed, t)
            );
        }
        else
        {
            // 0% → 25%
            runSpeed = speed;
        }
    }
    protected void PreventRangeValue()
    {
        if (energy > maxEnergy)
            energy = maxEnergy;
        if (energy < 0)
            energy = 0;
        if (hunger > maxHunger)
            hunger = maxHunger;
        if (hunger < 0)
            hunger = 0;
        if (runSpeed > maxRunSpeed)
            runSpeed = maxRunSpeed;
        if (runSpeed < 0)
            runSpeed = 0;
    }
    protected void PreserveEnergyAtRest(int amount)
    {
        if (energy < maxEnergy)
            energy += amount;
    }
    protected void UpdateNavMeshAgent()
    {
        switch (activityState)
        {
            case ActivityState.Chase:
            case ActivityState.Flee:
                navMeshAgent.speed = runSpeed;
                break;
            case ActivityState.Sleep:
                navMeshAgent.speed = 0;
                break;
            default:
                navMeshAgent.speed = speed;
                break;
        }
    }
    #endregion

}
