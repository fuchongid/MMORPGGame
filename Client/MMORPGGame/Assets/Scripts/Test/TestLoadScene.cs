using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestLoadScene : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetKeyUp(KeyCode.A))
        {
            SceneMgr.Instance.LoadToCity();
        }

        
    }
}
