using UnityEngine;

public class TouchHandler : MonoBehaviour
{
    private Vector2 m_TempFingerPos1;
    private Vector2 m_TempFingerPos2;

    private Vector2 m_OldFingerPos1;
    private Vector2 m_OldFingerPos2;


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
#if UNITY_EDITOR || UNITY_STANDALONE_WIN
        if(Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            CameraCtrl_1.Instance.SetCameraZoom(CameraCtrl_1.ZoomType.IN);
        }
        else if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            CameraCtrl_1.Instance.SetCameraZoom(CameraCtrl_1.ZoomType.OUT);

        }

#elif UNITY_ANDROID || UNITY_IPHONE
        //
        if (Input.touchCount >  1)
        {
            if(Input.GetTouch(0).phase == TouchPhase.Moved || Input.GetTouch(1).phase == TouchPhase.Moved)
            {
                m_TempFingerPos1 = Input.GetTouch(0).position;
                m_TempFingerPos2 = Input.GetTouch(1).position;

                float value = Vector2.Distance(m_OldFingerPos1, m_OldFingerPos2) - Vector2.Distance(m_TempFingerPos1, m_TempFingerPos2);
                if (value < 0)
                {
                    //放大
                    CameraCtrl_1.Instance.SetCameraZoom(CameraCtrl_1.ZoomType.IN);
                }
                else
                {
                    //缩小
                    CameraCtrl_1.Instance.SetCameraZoom(CameraCtrl_1.ZoomType.OUT);
                }
            }
        }
#endif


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
