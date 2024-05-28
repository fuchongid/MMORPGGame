using UnityEngine;

public class TouchHandler : MonoBehaviour
{
    /// <summary>
    /// 手指上一次的位置
    /// </summary>
    private Vector2 m_OldFingerPos;
    /// <summary>
    /// 手指滑动方向
    /// </summary>
    private Vector2 m_Dir;



    private void DebugText(string text, params object[] format)
    {
        //bottomLabel.text = string.Format(text, format);
        Debug.Log(string.Format(text, format));
    }

    private void OnEnable()
    {
        Debug.Log("TouchHandler OnEnable");

    }

    private void OnDestroy()
    {
        
    }


    private Vector2 mouseLook;
    private bool isButtonDown;
    [SerializeField]
    /// <summary>
    /// 灵敏度
    /// </summary>
    [Range(0.1f, 5.0f)]
    private float sensitivity = 1.0f;
    private void Update()
    {

        MouseButtonClick();
        MouseWheelRolling();

    }

    //--------------------
    //鼠标滚轮操作
    private void MouseWheelRolling()
    {

    }

    //-------------------------
    //鼠标点击操作
    private void MouseButtonClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isButtonDown = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isButtonDown = false;
        }

        //触屏
        //if (Input.touchCount > 0)
        //{
        //    isButtonDown = true;
        //}
        //else
        //{
        //    isButtonDown = false;
        //}

        if (isButtonDown)
        {
            CameraRotate();
        }
    }    

    //镜头旋转
    private void CameraRotate()
    {
        Vector2 input;

        input = new Vector2
       (
           Input.GetAxisRaw("Mouse X"),
           Input.GetAxisRaw("Mouse Y")
       );

        //触屏
        //  input = new Vector2
        //(
        //    Input.GetTouch(0).deltaPosition.x,
        //    Input.GetTouch(0).deltaPosition.y
        //);

        mouseLook += input * sensitivity;

        CameraCtrl_1.Instance.CameraRotate(mouseLook);
    }

    //private void DragTo(float screenX, float screenY)
    //{
    //    Vector2 fingerPos = new Vector2(screenX, screenY);
    //    m_Dir = fingerPos - m_OldFingerPos;
    //    m_OldFingerPos.Set(m_Dir.x, m_Dir.y);
    //    Debug.Log("m_Dir.x = " + m_Dir.x + ", mDir.y = " + m_Dir.y);
    //    if (m_Dir.x == 0 && m_Dir.y == 0)
    //    {
    //        return;
    //    }

    //    if (m_Dir.y < m_Dir.x && m_Dir.y > -m_Dir.x)
    //    {
    //        //向左
    //        Debug.Log("向左");
    //        CameraCtrl_1.Instance.SetCameraRotate(0);
    //    }
    //    else if (m_Dir.y > m_Dir.x && m_Dir.y < -m_Dir.x)
    //    {
    //        //向右
    //        Debug.Log("向右");
    //        CameraCtrl_1.Instance.SetCameraRotate(1);
    //    }
    //    else if (m_Dir.y > m_Dir.x && m_Dir.y > -m_Dir.x)
    //    {
    //        //向上
    //        Debug.Log("向上");
    //        CameraCtrl_1.Instance.SetCameraUpAndDown(0);
    //    }
    //    else
    //    {
    //        //向下
    //        Debug.Log("向下");
    //        CameraCtrl_1.Instance.SetCameraUpAndDown(1);
    //    }

    //}

    //private void EndDrag(float velocityXScreen, float velocityYScreen)
    //{
    //    Debug.Log("End Drag");
    //}

}
