
using UnityEngine;
using UnityEngine.UI;

public class UISceneCityCtrl : UISceneBase
{
    protected override void OnBtnClick(Button btn)
    {
        //Debug.Log("按钮名称 : " + btn.gameObject.name);
        switch(btn.gameObject.name)
        {
            case "btnHead":
                OpenRoleInfo();
                break;
        }

    }

    private void OpenRoleInfo()
    {
        UIViewUtil.Instance.OpenWindow(WindowUIType.RoleInfo);
    }
}
