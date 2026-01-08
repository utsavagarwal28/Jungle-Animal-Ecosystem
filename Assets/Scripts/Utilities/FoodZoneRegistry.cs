using System.Collections.Generic;

public static class FoodZoneRegistry
{
    private static List<FoodZoneBase> allFoodZones = new List<FoodZoneBase>();

    public static void Register(FoodZoneBase zone)
    {
        if (!allFoodZones.Contains(zone))
            allFoodZones.Add(zone);
    }

    public static void Unregister(FoodZoneBase zone)
    {
        if (allFoodZones.Contains(zone))
            allFoodZones.Remove(zone);
    }

    public static List<FoodZoneBase> GetAllZones()
    {
        return allFoodZones;
    }
}
