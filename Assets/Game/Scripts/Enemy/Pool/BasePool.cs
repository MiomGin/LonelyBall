using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//public interface IPool
//{
//    void InitPool();
//    void DestroyPool();
//    void SetAttackType(AttackType _attackType);
//}

public enum AttackType
{
    AllOnce,    // Ò»ÅÅ
    Random      // Ëæ»ú
}

[System.Serializable]
public class PoolInfo
{
    public AttackType attackType;
    public int maxCount;
    public float spawnInterval;
}

//[System.Serializable]
//public class SpawnInfo
//{
//    [Range(0, 3)] public int layer;
//    [Range(-7.5f, 7.5f)] public float spawnPosX;
//    [Range(-5f, 5f)] public float spawnPosY;
//}

public abstract class BasePool : MonoBehaviour
{    
    public GameObject prefab;
    
    //[HideInInspector] public List<SpawnInfo> spawnInfo;

    [HideInInspector] public PoolInfo poolInfo;
    [HideInInspector] public bool canSpawn;
    [HideInInspector] public bool objSpawning;

    protected int currentCount;

    public virtual void InitPool()
    {
        InitSingleton();
        canSpawn = true;
        currentCount = 0;
        StartCoroutine(SpawnRoutine());
    }

    public virtual void DestroyPool()
    {
        //canSpawn = false;
        Destroy(this.gameObject);
    }

    protected virtual void InitSingleton() { }

    public void SetPoolInfo(PoolInfo _poolInfo)
    {
        poolInfo = _poolInfo;
    }

    private IEnumerator SpawnRoutine()
    {
        while (canSpawn)
        {
            if (currentCount < poolInfo.maxCount)
            {
                SpawnInstance();
                yield return new WaitForSeconds(poolInfo.spawnInterval);
            }
            else
            {
                yield return null;
            }
        }

    }
    protected virtual void SpawnInstance() { }
    public virtual void DestroyInstance(Component obj) { }
}

//public abstract class BasePool<T> : MonoBehaviour, IPool where T : Component
//{

//    public GameObject prefab;
//    public bool canSpawn;
//    public int maxCount;
//    public float spawnInterval;

//    public AttackType attackType;

//    protected int currentCount;

//    public void InitPool()
//    {
//        InitSingleton();
//        canSpawn = true;
//        currentCount = 0;
//        StartCoroutine(SpawnRoutine());
//    }
//    public void DestroyPool()
//    {
//        canSpawn = false;
//        currentCount = 0;
//    }

//    protected virtual void InitSingleton() { }

//    //public AttackType GetAttackType()
//    //{
//    //    return attackType;
//    //}

//    public void SetAttackType(AttackType _attackType)
//    {
//        attackType =  _attackType;
//    }

//    private IEnumerator SpawnRoutine()
//    {
//        while (true)
//        {
//            if (canSpawn && currentCount < maxCount)
//            {
//                SpawnInstance();
//                yield return new WaitForSeconds(spawnInterval);
//            }
//            else
//            {
//                yield return null;
//            }
//        }

//    }

//    protected virtual void SpawnInstance()
//    {
//        GameObject obj = Instantiate(prefab);
//        obj.transform.SetParent(this.transform);
//        T controller = obj.GetComponent<T>();
//        currentCount++;
//    }

//    public void DestroyInstance(T obj)
//    {
//        Destroy(obj.gameObject);
//        currentCount--;
//    }
//}
