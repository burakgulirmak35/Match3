using UnityEngine;
using System.Collections.Generic;

public class CandyPool : MonoBehaviour
{
    public static CandyPool Instance { get; private set; }

    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 64;

    private Queue<Candy> _pool = new Queue<Candy>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Initialize()
    {
        for (int i = 0; i < initialSize; i++)
        {
            CreateNew();
        }
    }

    private Candy CreateNew()
    {
        GameObject obj = Instantiate(prefab, transform);
        obj.SetActive(false);

        Candy candy = obj.GetComponent<Candy>();
        _pool.Enqueue(candy);

        return candy;
    }

    public Candy Get()
    {
        if (_pool.Count == 0)
            CreateNew();

        Candy candy = _pool.Dequeue();
        candy.gameObject.SetActive(true);
        return candy;
    }

    public void Return(Candy candy)
    {
        candy.gameObject.SetActive(false);
        _pool.Enqueue(candy);
    }
}