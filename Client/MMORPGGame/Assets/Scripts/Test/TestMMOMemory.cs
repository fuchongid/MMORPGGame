using System;
using System.Collections.Generic;
using UnityEngine;

public class TestMMOMemory : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

        List<ProductEntity> dataList = ProductDBModel.Instance.GetDataList();
        Debug.Log("data Count = " + dataList.Count);
        //Debug.Log(ProductDBModel.Instance.Get(5).Name);
        //foreach (ProductEntity entity in dataList)
        //{
        //    Debug.Log("Id : " + entity.Id);
        //    Debug.Log("Name : " + entity.Name);
        //}

        ProductDBModel.Instance.Test();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

