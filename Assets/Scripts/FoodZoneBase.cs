using UnityEngine;

public enum FoodType { Grass, Plant, Fruit }
public abstract class FoodZoneBase : MonoBehaviour
{
    [Header("Food Data")]
    public FoodType foodType;
    public int maxQuantity;
    public int currentQuantity;
    public bool hasEnoughFood = true;

    [HideInInspector] public SphereCollider sphere;
    [HideInInspector] public float radius;

    void Awake()
    {
        sphere = GetComponent<SphereCollider>();
        radius = ColliderUtils.GetWorldRadius(sphere);

    }

    private void Start()
    {
        FoodZoneRegistry.Register(this);

        GameClock.Instance.TimeZoneChanged.AddListener(call: ManageFoodGrowth);

    }

    void OnDestroy()
    {
        FoodZoneRegistry.Unregister(this);

        GameClock.Instance.TimeZoneChanged.RemoveListener(ManageFoodGrowth);
    }

    void Update()
    {

        ManageFoodZoneColor();

    }

    private void ManageFoodZoneColor()
    {
        Color tempColor;
        float alpha = sphere.GetComponent<Renderer>().material.color.a;
        if (currentQuantity <= (10 * maxQuantity) / 100)
        {
            tempColor = Color.red;
            hasEnoughFood = false;
        }
        else if (currentQuantity <= (25 * maxQuantity) / 100)
        {
            tempColor = Color.red;
            hasEnoughFood = true;
        }
        else if (currentQuantity <= (50 * maxQuantity) / 100)
        {
            tempColor = Color.yellow;
            hasEnoughFood = true;
        }
        else
        {
            tempColor = Color.green;
            hasEnoughFood = true;
        }
        tempColor.a = alpha;
        sphere.GetComponent<Renderer>().material.color = tempColor;
    }

    public bool IsInside(Vector3 pos)
    {
        return Vector3.Distance(pos, transform.position) <= radius;
    }

    public Vector3 GetRandomPoint()
    {
        Vector3 pos = transform.position + Random.insideUnitSphere * radius;

        return new Vector3(pos.x, 0, pos.y);
    }

    private void ManageFoodGrowth(string timeZone)
    {
        if (timeZone == "Night")
        {
            if (currentQuantity < maxQuantity)
                EventDebuggers.Instance.StartMessageCoroutine("Food Resupplied");
            currentQuantity += (20 * maxQuantity) / 100;
            if (currentQuantity > maxQuantity) currentQuantity = maxQuantity;
        }
    }
}