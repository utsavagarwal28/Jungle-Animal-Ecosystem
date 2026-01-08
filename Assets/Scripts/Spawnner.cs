using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class Spawnner : MonoBehaviour
{
    public static Spawnner Instance;

    [Header("Spawnners")]
    public List<SphereCollider> spawnnerList;

    [Header("Spawnable Prefabs")]
    [SerializeField] private List<Animal> animalList;
    public List<Animal> activeAnimalList = new();

    private float radius = 5;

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

        if (spawnnerList.Count != transform.childCount)
            for (int i = 0; i < transform.childCount; i++)
                spawnnerList.Add(transform.GetChild(i).GetComponent<SphereCollider>());

    }

    private void Start()
    {
        AnimalPool.Instance.AddAnimalPrefabs(animalList);
    }

    public void SetSpawn(Animal animal)
    {
        foreach (var spawnner in spawnnerList)
        {
            if (animal.tag == spawnner.tag)
            {
                animal.transform.parent = spawnner.transform;
                animal.gameObject.SetActive(true);
                activeAnimalList.Add(animal);
                return;
            }
        }

    }

    public Vector3 GetRandomPoint(SphereCollider sphere)
    {
        Vector3 pos = sphere.transform.position + new Vector3(Random.Range(-radius, radius), 0, Random.Range(-radius, radius));

        return new Vector3(pos.x, 0, pos.z);
    }
}
