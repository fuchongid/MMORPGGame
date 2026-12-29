using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGameServerEnterView : UIWindowViewBase
{
    public TextMeshProUGUI TxtDefaultGameServer;
    public Button BtnSelectGameServer;
    public Button BtnEnterGameServer;

    public void SetUI(RetGameServerEntity entity)
    {
        TxtDefaultGameServer.text = entity.Name;
    }

    protected override void OnBtnClick(Button btn)
    {
        base.OnBtnClick(btn);

        switch (btn.name)
        {
            case "BtnSelectGameServer":
                UIDispatcher.Instance.Dispatch(ConstDefine.UIGameServerEnterView_BtnSelectGameServer);
                break;
            case "BtnEnterGameServer":
                UIDispatcher.Instance.Dispatch(ConstDefine.UIGameServerEnterView_BtnEnterGameServer);
                break;
        }
    }
}