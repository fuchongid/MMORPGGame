using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRegView : UIWindowViewBase
{
    public TMP_InputField txtUserName;
    public TMP_InputField txtPwd;
    public TMP_InputField txtInviteCode;
    protected override void OnBtnClick(Button btn)
    {
        base.OnBtnClick(btn);

        switch (btn.name)
        {
            case "BtnReg":
                //直接登录
                UIDispatcher.Instance.Dispatch(ConstDefine.UIRegView_BtnReg);
                break;
            case "BtnToLogin":
                //直接登录
                UIDispatcher.Instance.Dispatch(ConstDefine.UIRegView_BtnToLogin);
                break;

            
        }

    }
}
