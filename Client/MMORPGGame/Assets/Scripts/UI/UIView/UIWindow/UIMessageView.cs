using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMessageView : MonoBehaviour
{
    /// <summary>
    /// 标题
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI txtTitle;

    /// <summary>
    /// 内容
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI txtMessage;

    /// <summary>
    /// 确认按钮
    /// </summary>
    [SerializeField]
    private Button btnOk;

    /// <summary>
    /// 取消按钮
    /// </summary>
    [SerializeField]
    private Button btnCancel;

    public Action OnOkClickHandler;
    public Action OnCancelClickHandler;

    void Awake()
    {
        addBtnListener();
    }

    private void addBtnListener()
    {
        btnOk.onClick.AddListener(() => OnOkClick());
        btnCancel.onClick.AddListener(() => OnCancelClick());
    }

    private void OnOkClick()
    {
        OnOkClickHandler?.Invoke();
        this.Hide();
    }

    private void OnCancelClick()
    {
        OnCancelClickHandler?.Invoke();
        this.Hide();
    }

    public void Show(string title, string message, MessageViewType msgType, Action okAction, Action cancelAction)
    {
        this.gameObject.transform.localPosition = Vector3.zero;

        if (msgType == MessageViewType.Ok)
        {
            btnCancel.gameObject.SetActive(false);
        }
        else
        {
            btnCancel.gameObject.SetActive(true);
        }

        txtTitle.text = title;
        txtMessage.text = message;

        this.OnOkClickHandler = okAction;
        this.OnCancelClickHandler = cancelAction;


    }

    public void Hide()
    {
        this.gameObject.transform.localPosition = new Vector3 (0, 5000, 0);
    }



}