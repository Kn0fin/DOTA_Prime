using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Универсальный пул объектов для крипов.
/// Позволяет переиспользовать GameObject вместо Instantiate/Destroy.
/// Поддерживает несколько типов крипов через ключ (CreepConfig).
/// 
/// Вешается на: пустой GameObject "CreepPool" на сцене.
/// </summary>
public class CreepPool : MonoBehaviour
{
    [Tooltip("Начальное количество экземпляров для прогрева (на каждый тип)")]
    [SerializeField] private int _prewarmCount = 5;

    private static CreepPool _instance;
    
    public static CreepPool Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("CreepPool");
                _instance = go.AddComponent<CreepPool>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }
    
    /// Словарь пулов: ключ — prefab (из CreepConfig), значение — очередь неактивных объектов.
    private readonly Dictionary<GameObject, Queue<GameObject>> _pools = new();
    
    /// Родительский объект для неактивных крипов (для порядка в Hierarchy).
    private Transform _poolParent;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        _poolParent = new GameObject("PooledCreeps").transform;
        _poolParent.SetParent(transform);
    }
    
    /// Прогрев пула: создаёт заданное количество неактивных экземпляров.
    /// Вызывается при старте игры для каждого типа крипа.
    public void Prewarm(GameObject prefab, int count = 0)
    {
        if (prefab == null) return;

        int actualCount = count > 0 ? count : _prewarmCount;

        if (!_pools.ContainsKey(prefab))
        {
            _pools[prefab] = new Queue<GameObject>();
        }

        for (int i = 0; i < actualCount; i++)
        {
            GameObject instance = CreateInstance(prefab);
            instance.SetActive(false);
            _pools[prefab].Enqueue(instance);
        }
    }
    
    /// Получить крипа из пула (или создать нового, если пул пуст).
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null)
        {
            Debug.LogError("[CreepPool] Prefab is null!");
            return null;
        }

        if (!_pools.ContainsKey(prefab))
        {
            _pools[prefab] = new Queue<GameObject>();
        }

        GameObject instance;

        if (_pools[prefab].Count > 0)
        {
            instance = _pools[prefab].Dequeue();
            
            if (instance == null)
            {
                instance = CreateInstance(prefab);
            }
        }
        else
        {
            instance = CreateInstance(prefab);
        }

        instance.transform.position = position;
        instance.transform.rotation = rotation;
        instance.SetActive(true);

        return instance;
    }
    
    /// Вернуть крипа в пул (деактивировать и сохранить для переиспользования).
    public void Return(GameObject prefab, GameObject instance)
    {
        if (instance == null) return;

        instance.SetActive(false);
        instance.transform.SetParent(_poolParent);

        if (prefab == null)
        {
            return;
        }

        if (!_pools.ContainsKey(prefab))
        {
            _pools[prefab] = new Queue<GameObject>();
        }

        _pools[prefab].Enqueue(instance);
    }
    
    /// Возвращает количество доступных объектов в пуле для указанного префаба.
    public int GetAvailableCount(GameObject prefab)
    {
        if (prefab == null || !_pools.ContainsKey(prefab))
            return 0;

        return _pools[prefab].Count;
    }
    
    public void ClearAll()
    {
        foreach (var kvp in _pools)
        {
            while (kvp.Value.Count > 0)
            {
                GameObject obj = kvp.Value.Dequeue();
                if (obj != null)
                    Destroy(obj);
            }
        }

        _pools.Clear();
    }

    private GameObject CreateInstance(GameObject prefab)
    {
        GameObject instance = Instantiate(prefab, _poolParent);
        instance.name = prefab.name;
        return instance;
    }
}
