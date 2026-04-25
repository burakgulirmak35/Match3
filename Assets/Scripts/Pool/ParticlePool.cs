using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlePool : MonoBehaviour
{
    [Header("0: Blue | 1: Green | 2: Purple | 3: Red | 4: Yellow")]
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private int initialSize = 10;
    [SerializeField] private float particleDuration = 0.5f;
    [SerializeField] private Transform container;
    private List<Queue<GameObject>> _pools;

    private void Awake()
    {
        Initialize();
    }

    private GameObject _tempObject;
    private Queue<GameObject> _tempQueue;
    private Transform _parent;

    public void Initialize()
    {
        _pools = new List<Queue<GameObject>>(prefabs.Length);

        _parent = container != null ? container : transform;

        for (int i = 0; i < prefabs.Length; i++)
        {
            _tempQueue = new Queue<GameObject>();

            for (int j = 0; j < initialSize; j++)
            {
                _tempObject = Instantiate(prefabs[i], _parent);
                _tempObject.SetActive(false);
                _tempQueue.Enqueue(_tempObject);
            }

            _pools.Add(_tempQueue);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnCandyClearedFx += PlayFx;
    }

    private void OnDisable()
    {
        GameEvents.OnCandyClearedFx -= PlayFx;
    }

    private void PlayFx(CandyType type, Vector3 pos)
    {
        int index = (int)type - 1;
        Play(index, pos);
    }


    public void Play(int index, Vector3 position)
    {
        if (index < 0 || index >= _pools.Count) return;

        if (_pools[index].Count == 0) return;

        _tempObject = _pools[index].Dequeue();

        _tempObject.transform.position = position;
        _tempObject.SetActive(true);

        StartCoroutine(ReturnAfter(index, _tempObject));
    }

    private IEnumerator ReturnAfter(int index, GameObject fx)
    {
        yield return new WaitForSeconds(particleDuration);

        fx.SetActive(false);
        _pools[index].Enqueue(fx);
    }
}