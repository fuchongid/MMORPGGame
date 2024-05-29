using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 场景控制器
/// </summary>
public class TestSceneCtrl_1 : MonoBehaviour
{
    [SerializeField]
    //创建箱子的区域
    private Transform transCreateBox;
    [SerializeField]
    /// <summary>
    /// 箱子父容器
    /// </summary>
    private Transform boxParent;

    private GameObject m_boxPrefab;

    [SerializeField]
    /// <summary>
    /// 最大数量
    /// </summary>
    private int m_MaxCount = 10;
    /// <summary>
    /// 当前箱子数量
    /// </summary>
    private int m_Count = 0;
    /// <summary>
    /// 下次创建时间
    /// </summary>
    private float m_NextCloneTime = 0f;
    [SerializeField]
    /// <summary>
    /// 创建箱子时间间隔
    /// </summary>
    private float m_CreateDeltaTime = 1f;

    //private List<GameObject> m_Boxes;

    //记录删除数据
    private string m_BoxKey = "BoxKey";
    private int m_PrevCount;
    private void Start()
    {
        //m_Boxes = new List<GameObject>();
        m_boxPrefab = Resources.Load("Prefabs/Items/Box") as GameObject;
        m_PrevCount = PlayerPrefs.GetInt(m_BoxKey, 0);

        Debug.Log("箱子预设:" + m_boxPrefab);



    }


    private void Update()
    {
        checkCloneBox();
        
    }

    private void checkCloneBox()
    {
        if(m_Count >= m_MaxCount)
        {
            return;
        }

        float curTime = Time.time;
        if(m_NextCloneTime == 0f || curTime >= m_NextCloneTime)
        {
            m_NextCloneTime = curTime + m_CreateDeltaTime;

            //clone
            //Instantiate(m_boxPrefab, transCreateBox);
            GameObject go = Instantiate(m_boxPrefab);
            go.transform.SetParent(boxParent);

            //利用plane的缩放系数，将plane的坐标点转换成全局坐标点
            go.transform.position = transCreateBox.transform.TransformPoint(new Vector3(Random.Range(-0.5f, 0.5f), 0, Random.Range(-0.5f, 0.5f)));
            //m_Boxes.Add(go);
            BoxCtrl_1 boxCtrl = go.GetComponent<BoxCtrl_1>();
            if(boxCtrl != null)
            {
                boxCtrl.OnHit = BoxHit;
                m_Count++;
            }
        }


    }

    private void BoxHit(GameObject go)
    {
        Destroy(go);
        m_Count--;
        m_PrevCount++;
        PlayerPrefs.SetInt(m_BoxKey, m_Count);
        Debug.Log("累计拾取了:" + m_PrevCount);
    }
}
