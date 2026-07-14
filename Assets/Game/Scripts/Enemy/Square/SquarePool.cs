using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class SquarePool : BasePool
{
    //private Queue<SquareSpawnInfo> spawnInfoQueue;
    //private int spawnInfoIndex;

    // 改成完成时发送信号，等待SquareEndState接收后销毁Pool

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
    //}

    //private void Start()
    //{
    //    InitPool();
    //}

    protected override void InitSingleton()
    {
        //spawnInfoQueue = new Queue<SquareSpawnInfo>(spawnInfo);
        
        //spawnInfoIndex = 0;

    }

    protected override void SpawnInstance()
    {
        if (poolInfo.attackType != AttackType.AllOnce)
        {
            SpawnSet();
        }
        else
        {
            for (int i = 0; i < poolInfo.maxCount; i++)
            {
                SpawnSet();
            }
        }

    }

    private void SpawnSet()
    {
        //if (spawnInfoIndex == spawnInfo.Count - 1 && poolInfo.attackType != AttackType.Random)
        //{
        //    GameStateSystem.Instance.phaseCompleted = true;
        //    return;
        //}

        GameObject obj = Instantiate(prefab);
        obj.transform.SetParent(this.transform);
        var controller = obj.GetComponent<SquareController>();
        controller.attackType = poolInfo.attackType;
        controller.pool = this;

        //if (poolInfo.attackType != AttackType.Random)
        //{
        //    //controller.spawnInfo = spawnInfoQueue.Dequeue();
        //    controller.spawnInfo = spawnInfo[spawnInfoIndex];
        //    spawnInfoIndex++;
        //}    
        
        controller.InitSquareLayer();
        controller.InitSquarePosition();
        
        currentCount++;
    }

    public override void DestroyInstance(Component obj)
    {
        Destroy(obj.gameObject);
        currentCount--;
    }

    //public GameObject squarePrefab;         // square预制体
    //public int currentSquares;
    //public int maxSquares;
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
    //    currentSquares = 0;
    //}
    //private void Start()
    //{
    //    canSpawn = false;
    //    StartCoroutine(SpawnSquares());
    //}

    //private IEnumerator SpawnSquares()
    //{
    //    while (true)
    //    {
    //        if(canSpawn && currentSquares < maxSquares)
    //        {
    //            SpawnSquare();
    //            yield return new WaitForSeconds(spawnInterval);
    //        }
    //        else
    //        {
    //            yield return null;  
    //        }

    //    }

    //}


    //private void SpawnSquare()
    //{
    //    GameObject squareObject = Instantiate(squarePrefab);
    //    squareObject.transform.SetParent(this.transform);

    //    SquareController squareController = squareObject.GetComponent<SquareController>();
    //    currentSquares++;
    //}

    //public void DestroySquare(SquareController square)
    //{
    //    Destroy(square.gameObject);
    //    currentSquares--;
    //}

}
