using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRoleInfoCtrl : UIWindowBase
{
    protected override void OnBtnClick(Button btn)
    {
        switch (btn.gameObject.name)
        {
            case "btnClose":
                Close();
                break;
        }
    }
}
