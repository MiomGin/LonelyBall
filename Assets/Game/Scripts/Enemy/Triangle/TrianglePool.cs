using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrianglePool : BasePool
{

    //private void Start()
    //{
    //    canSpawn = false;
    //    StartCoroutine(SpawnTriangles());
    //}

    protected override void SpawnInstance()
    {
        SpawnSet();

    }


    private void SpawnSet()
    {
        GameObject obj = Instantiate(prefab);
        obj.transform.SetParent(this.transform);
        var controller = obj.GetComponent<TriangleController>();
        //controller.attackType = poolInfo.attackType;
        controller.pool = this;

        controller.InitTriangleLayer();
        controller.InitTrianglePosition();

        currentCount++;
    }

    public override void DestroyInstance(Component obj)
    {
        Destroy(obj.gameObject);
        currentCount--;
    }

}
