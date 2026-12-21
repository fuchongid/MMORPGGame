using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILoginView : UIWindowViewBase
{
    public TMP_InputField txtUserName;
    public TMP_InputField txtPwd;
    protected override void OnBtnClick(Button btn)
    {
        base.OnBtnClick(btn);

        switch (btn.name)
        {
            case "BtnLogin":
                //直接登录
                UIDispatcher.Instance.Dispatch(ConstDefine.UILoginView_BtnLogin);
                break;

            case "BtnToReg":
                UIDispatcher.Instance.Dispatch(ConstDefine.UILoginView_BtnToReg);
                break;
        }

    }

}
