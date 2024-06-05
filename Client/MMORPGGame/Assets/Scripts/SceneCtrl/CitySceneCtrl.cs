using UnityEngine;

public class CitySceneCtrl : MonoBehaviour
{
    /// <summary>
    /// 主角出生点
    /// </summary>
    [SerializeField]
    private Transform m_PlayerBornPos;

    void Awake()
    {
        SceneUIMgr.Instance.LoadSceneUI(SceneUIMgr.SceneUIType.MainCity);
    }

    void Start()
    {
        //加载玩家
        GameObject obj = RoleMgr.Instance.LoadPlayer("Role_MainPlayer");
        if(m_PlayerBornPos != null)
        {
            obj.transform.position = m_PlayerBornPos.position;
        }
        else
        {
            obj.transform.position = new Vector3(500, 18, 410);
        }
        obj.transform.SetParent(GameObject.Find("Characters").transform);

        //给当前玩家赋值
        //Debug.Log("GameObject.name = " + obj.name);

        GlobalInit.Instance.CurPlayer = obj.GetComponent<RoleCtrl>();
        GlobalInit.Instance.CurPlayer.Init(RoleType.MainPlayer, new RoleInfoBase(), new RoleMainPlayerCityAI());


        //StartCoroutine(AddParent(obj));
    }

    //IEnumerator AddParent(GameObject obj)
    //{
    //    yield return new WaitForSeconds(0.5f);
    //    Debug.Log("AddParent transform = " + transform);
    //    Debug.Log("AddParent transform.gameobject = " + transform.gameObject);
    //    Debug.Log("AddParent transform.parent = " + transform.parent);
    //    Transform characters = GameObject.Find("Characters").transform;
    //    Debug.Log("AddParent characters = " + characters);
    //    obj.transform.SetParent(characters, true);
    //    yield return null;
    //}

}
