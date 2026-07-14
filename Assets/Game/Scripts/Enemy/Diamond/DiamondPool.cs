using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondPool : BasePool
{
    //public static DiamondPool Instance { get; private set; }  // 单例实例

    //public GameObject diamondPrefab;        // diamond预制体
    //public int currentDiamonds;
    //public int maxDiamonds;
    //public float spawnInterval;             // 生成实例时间间隔
    //public bool canSpawn;

    //private void Awake()
    //{
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //    currentDiamonds = 0;
    //}
    //private void Start()
    //{
    //    canSpawn = false;
    //    // 启动协程定期生成钻石
    //    StartCoroutine(SpawnDiamonds());
    //}

    protected override void SpawnInstance()
    {
        SpawnSet();
    }


    private void SpawnSet()
    {
        //GameObject diamondObject = Instantiate(diamondPrefab);
        //diamondObject.transform.SetParent(this.transform);

        //DiamondController diamondController = diamondObject.GetComponent<DiamondController>();
        //currentDiamonds++;
        GameObject obj = Instantiate(prefab);
        obj.transform.SetParent(this.transform);
        var controller = obj.GetComponent<DiamondController>();
        //controller.attackType = poolInfo.attackType;
        controller.pool = this;

        controller.InitDiamondLayer();
        controller.InitDiamondPosition();

        currentCount++;
    }

    public override void DestroyInstance(Component obj)
    {
        Destroy(obj.gameObject);
        currentCount--;
    }

}
