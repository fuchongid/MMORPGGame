/*
 2 * ==============================================================================
 3 *
 4 * Filename: TestSceneCtrl.cs
 5 * Description: 
 6 *
 7 * Version: v.1.0
 8 * Created: 2022-05-20 10:20:17
10 *
11 * Author: FuChong
12 * Company: 闲好网络
13 *
14 * ==============================================================================
15 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSceneCtrl : MonoBehaviour
{
    /// <summary>
    /// 创建箱子的区域
    /// </summary>
    [SerializeField]
    private Transform transCreateBox;

    /// <summary>
    /// 箱子容器
    /// </summary>
    [SerializeField]
    private Transform boxContainer;

    /// <summary>
    /// 箱子的预设
    /// </summary>
    private GameObject m_BoxPrefab;

    /// <summary>
    /// 当前箱子的数量
    /// </summary>
    private int m_CurrCount = 0;

    /// <summary>
    /// 最大数量
    /// </summary>
    private int m_MaxCount = 10;

    /// <summary>
    /// 下次克隆时间
    /// </summary>
    private float m_NextCloneTime = 0f;
    private string m_BoxKey = "BoxKey";

    private int m_PreCount;
    /// <summary>
    /// 单例
    /// </summary>
    public static TestSceneCtrl Instance;

    public event System.Action OnChange;

    void Awake() 
    {
        Instance = this;
    }

    void Start()
    {
        m_BoxPrefab = Resources.Load("Prefabs/Items/Box") as GameObject;
        // Debug.Log("m_BoxPrefab:" + m_BoxPrefab);
        m_PreCount = PlayerPrefs.GetInt(m_BoxKey, 0);
    }

    // Update is called once per frame
    void Update()
    {
        // if(Input.GetKeyUp(KeyCode.S))
        // {
        //     if(OnChange != null)
        //     {
        //         OnChange();
        //     }
        // }

        if(m_CurrCount < m_MaxCount)
        {
            if(Time.time > m_NextCloneTime)
            {
                m_NextCloneTime = Time.time + 1f;
                //克隆
                GameObject objClone = Instantiate(m_BoxPrefab);
                objClone.transform.parent = boxContainer;
                //objClone.transform.position = transCreateBox.transform.TransformPoint(new Vector3(Random.Range(-0.5f, 0.5f), 0, Random.Range(-0.5f, 0.5f)));
                objClone.transform.localPosition = new Vector3(Random.Range(-0.5f, 0.5f), 0, Random.Range(-0.5f, 0.5f));
                //Debug.LogFormat("箱子位置:{0}", objClone.transform.position);
                
                BoxCtrl boxCtrl = objClone.GetComponent<BoxCtrl>();
                if(boxCtrl != null)
                {
                    //给委托赋值
                    boxCtrl.OnHit = BoxHit;
                    m_CurrCount ++;
                }
            }
        }
    }

    private void BoxHit(GameObject obj)
    {
        //点中箱子
        m_CurrCount --;
        m_PreCount++;
        PlayerPrefs.SetInt(m_BoxKey, m_PreCount);
        GameObject.Destroy(obj);
        Debug.Log("累计拾取了" + m_PreCount + "个箱子");
    }
}
