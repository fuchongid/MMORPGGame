using UnityEngine;
using UnityEngine.EventSystems;

public class CitySceneCtrl : MonoBehaviour
{
    /// <summary>
    /// 主角出生点
    /// </summary>
    [SerializeField]
    private Transform m_PlayerBornPos;

    void Awake()
    {
        //SceneUIMgr.Instance.LoadSceneUI(SceneUIMgr.SceneUIType.MainCity);
    }

    void Start()
    {
        //加载玩家
        GameObject obj = RoleMgr.Instance.LoadRole("Role_MainPlayer", RoleType.MainPlayer);
        if (m_PlayerBornPos != null)
        {
            obj.transform.position = m_PlayerBornPos.position;
        }
        else
        {
            obj.transform.position = new Vector3(500, 18, 410);
        }
        obj.transform.SetParent(GameObject.Find("SceneCtrl/PlayerBornPos").transform);

        #region 测试时，如果不是从登录界面进来的会缺少一些场景对象，在这里添加一下
        //给当前玩家赋值
        //Debug.Log("GameObject.name = " + obj.name);

        //场景如果没有添加GlobalInit，表示不是从登录进来的，所有要新创建一个全局初始化对象
        if (GlobalInit.Instance == null)
        {
            GameObject globalObj = GameObject.Find("GlobalInit");
            if (globalObj == null)
            {
                globalObj = new GameObject("GlobalInit");  // 场景里没有就新建一个
            }
            globalObj.AddComponent<GlobalInit>();
            GlobalInit.Instance.CurRoleNickName = "小花";
        }
        #endregion

        GlobalInit.Instance.CurPlayer = obj.GetComponent<RoleCtrl>();
        GlobalInit.Instance.CurPlayer.Init(RoleType.MainPlayer,
                                            new RoleInfoBase() { NickName = GlobalInit.Instance.CurRoleNickName, CurHp = 1000, MaxHp = 1000 },
                                            new RoleMainPlayerCityAI(GlobalInit.Instance.CurPlayer));
        //初始化ui玩家信息
        UIPlayerInfo.Instance.SetPlayerInfo();

        //加载完毕
        if(DelegateDefine.Instance.OnSceneLoadCompleted != null)
        {
            DelegateDefine.Instance.OnSceneLoadCompleted.Invoke();
        }


    }

    void Update()
    {
        OnPlayerClick();

        if (Input.GetKeyUp(KeyCode.B))
        {
            SceneMgr.Instance.LoadToShanGu();
        }

    }

    /// <summary>
    /// 玩家点击
    /// </summary>
    private void OnPlayerClick()
    {
        //判断点击到ui对象了
        if (EventSystem.current.IsPointerOverGameObject())
        {
            //点击ui对象
            //Debug.Log("点击到UI");
            return;
        }

        #region 点击屏幕
        //鼠标操作
        if (Input.GetMouseButtonUp(0))
        {
            //Debug.Log("点击屏幕");

            //从摄像机发出射线
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hitInfo;

            RaycastHit[] hitArr = Physics.RaycastAll(ray, Mathf.Infinity, 1 << LayerMask.NameToLayer("Role"));
            if (hitArr.Length > 0)
            {
                RoleCtrl hitRole = hitArr[0].collider.gameObject.GetComponent<RoleCtrl>();
                if(hitRole.CurRoleType == RoleType.Monster)
                {
                    //点击到怪身上
                    GlobalInit.Instance.CurPlayer.LockEnemy = hitRole;
                }
            }
            else
            {
                if (Physics.Raycast(ray, out hitInfo))
                {
                    if (hitInfo.collider.gameObject.name.Equals("Terrain", System.StringComparison.CurrentCultureIgnoreCase))
                    {
                        if (GlobalInit.Instance.CurPlayer != null)
                        {
                            GlobalInit.Instance.CurPlayer.LockEnemy = null;
                            GlobalInit.Instance.CurPlayer.MoveTo(hitInfo.point);
                        }

                    }
                }
            }
        }
        #endregion
    }

}
