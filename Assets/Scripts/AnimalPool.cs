using System.Collections.Generic;
using UnityEngine;

public class AnimalPool : MonoBehaviour
{
    public static AnimalPool Instance;

    public List<Animal> animalPrefabs = new List<Animal>();

    private void Awake()
    {
        #region Instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        #endregion
    }

    private void Start()
    {
        //AddAnimalPrefabs(Spawnner.Instance.animalList);
        GameClock.Instance.ClockHour.AddListener(startCycleSpawnAt12);
    }

    private void OnDisable()
    {
        GameClock.Instance.ClockHour.RemoveListener(startCycleSpawnAt12);
    }

    public void AddAnimalPrefabs(List<Animal> animalPrefabs)
    {
        this.animalPrefabs = animalPrefabs;
        CreatePool();
    }

    void CreatePool()
    {
        foreach (Animal prefab in animalPrefabs)
        {
            foreach (var spawnner in Spawnner.Instance.spawnnerList)
            {
                if (spawnner.tag == prefab.tag)
                {
                    SphereCollider spawnPoint = spawnner.GetComponent<SphereCollider>();
                    for (int count = 0; count < prefab.maxCount; count++)
                    {
                        Animal animal = Instantiate(prefab, Spawnner.Instance.GetRandomPoint(spawnPoint), Quaternion.identity, this.transform);
                        animal.name = $"{animal.tag} {count}";
                        animal.gameObject.SetActive(false);
                    }
                    break;
                }
            }
        }
        StartSpawn();
    }

    void StartSpawn()
    {
        foreach (Animal animal in animalPrefabs)
        {
            string animalTag = animal.tag;
            int count = animal.startCount;
            for (int i = 0; i < Instance.transform.childCount; i++)
            {
                Animal child = Instance.transform.GetChild(i).GetComponent<Animal>();
                if (animalTag == child.tag)
                {
                    Spawnner.Instance.SetSpawn(child);
                    EventDebuggers.Instance.StartMessageCoroutine($"{child} spawnned in the game.");
                    count--;
                    if (count == 0) break;
                }
            }
        }
    }

    void startCycleSpawnAt12(int time)
    {
        if (time == 0)
        {
            CycleSpawn();
        }
    }
    void CycleSpawn()
    {
        foreach (Animal animal in animalPrefabs)
        {
            string animalTag = animal.tag;
            bool check = false;
            for (int i = 0; i < Instance.transform.childCount; i++)
            {
                Animal child = Instance.transform.GetChild(i).GetComponent<Animal>();
                if (animalTag == child.tag)
                {
                    check = true;
                    Spawnner.Instance.SetSpawn(child);
                    EventDebuggers.Instance.StartMessageCoroutine($"{child} spawnned in the game");
                    break;
                }
            }
            if (!check) EventDebuggers.Instance.StartMessageCoroutine($"No more {animalTag} available in pool");
        }
    }

    public void Die(Animal animal)
    {
        Spawnner.Instance.activeAnimalList.Remove(animal);
        animal.gameObject.SetActive(false);
        animal.transform.parent = this.transform;
        animal.ResetValues();
        foreach (var spawnner in Spawnner.Instance.spawnnerList)
        {
            if (spawnner.tag == animal.tag)
            {
                SphereCollider spawnPoint = spawnner.GetComponent<SphereCollider>();
                animal.transform.position = Spawnner.Instance.GetRandomPoint(spawnPoint);
            }
        }
    }
}
