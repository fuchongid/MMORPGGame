using UnityEngine;
using UnityEngine.UI;

public class UISceneCityCtrl : UISceneBase
{
    protected override void OnBtnClick(Button btn)
    {
        //Debug.Log("°´Å¥Ãû³Æ : " + btn.gameObject.name);
        switch(btn.gameObject.name)
        {
            case "btnHead":
                OpenRoleInfo();
                break;
        }

    }

    private void OpenRoleInfo()
    {
        WindowUIMgr.Instance.OpenWindow(WindowUIType.RoleInfo);
    }
}
