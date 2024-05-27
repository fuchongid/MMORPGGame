using DigitalRubyShared;
using System.Collections;
using System.Collections.Generic;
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

    private RotateGestureRecognizer rotateGesture;
    /// <summary>
    /// 长按
    /// </summary>
    private LongPressGestureRecognizer longPressGesture;
    /// <summary>
    /// 多点
    /// </summary>
    private TapGestureRecognizer tripleTapGesture;

    private SwipeGestureRecognizer swipeGesture;


    private void DebugText(string text, params object[] format)
    {
        //bottomLabel.text = string.Format(text, format);
        Debug.Log(string.Format(text, format));
    }

    private void OnEnable()
    {
        Debug.Log("TouchHandler OnEnable");
        CreateLongPressGesture();


        //测试
        //多点触摸
        //CreatePlatformSpecificViewTripleTapGesture();
        //CreateSwipeGesture();
        //CreateRotateGesture();

    }

    private void OnDestroy()
    {
        RemoveLongPressGesture();
    }

    //------------------ 多点触摸------------------
    //private void CreatePlatformSpecificViewTripleTapGesture()
    //{
    //    tripleTapGesture = new TapGestureRecognizer();
    //    tripleTapGesture.StateUpdated += PlatformSpecificViewTapUpdated;
    //    tripleTapGesture.NumberOfTapsRequired = 3;
    //    //tripleTapGesture.PlatformSpecificView = bottomLabel.gameObject;
    //    FingersScript.Instance.AddGesture(tripleTapGesture);
    //}

    //private void PlatformSpecificViewTapUpdated(GestureRecognizer gesture)
    //{
    //    Debug.Log("gesture.State = " + gesture.State);
    //}

    //---------------------------------------------
    //private void SwipeGestureCallback(GestureRecognizer gesture)
    //{
    //    if (gesture.State == GestureRecognizerState.Ended)
    //    {
    //        HandleSwipe(gesture.FocusX, gesture.FocusY);
    //        DebugText("Swiped from {0},{1} to {2},{3}; velocity: {4}, {5}", gesture.StartFocusX, gesture.StartFocusY, gesture.FocusX, gesture.FocusY, swipeGesture.VelocityX, swipeGesture.VelocityY);
    //    }

    //    DebugText("滑动 ： gesture.State = " + gesture.State);
    //}

    //private void CreateSwipeGesture()
    //{
    //    swipeGesture = new SwipeGestureRecognizer();
    //    swipeGesture.Direction = SwipeGestureRecognizerDirection.Any;
    //    swipeGesture.StateUpdated += SwipeGestureCallback;
    //    swipeGesture.DirectionThreshold = 1.0f; // allow a swipe, regardless of slope
    //    FingersScript.Instance.AddGesture(swipeGesture);
    //}

    //private void HandleSwipe(float endX, float endY)
    //{
    //    Vector2 start = new Vector2(swipeGesture.StartFocusX, swipeGesture.StartFocusY);
    //    Vector3 startWorld = Camera.main.ScreenToWorldPoint(start);
    //    Vector3 endWorld = Camera.main.ScreenToWorldPoint(new Vector2(endX, endY));
    //    float distance = Vector3.Distance(startWorld, endWorld);
    //    startWorld.z = endWorld.z = 0.0f;

        //swipeLines.Add(startWorld);
        //swipeLines.Add(endWorld);

        //if (swipeLines.Count > 4)
        //{
        //    swipeLines.RemoveRange(0, swipeLines.Count - 4);
        //}

        //RaycastHit2D[] collisions = Physics2D.CircleCastAll(startWorld, 10.0f, (endWorld - startWorld).normalized, distance);

        //if (collisions.Length != 0)
        //{
        //    Debug.Log("Raycast hits: " + collisions.Length + ", start: " + startWorld + ", end: " + endWorld + ", distance: " + distance);

        //    Vector3 origin = Camera.main.ScreenToWorldPoint(Vector3.zero);
        //    Vector3 end = Camera.main.ScreenToWorldPoint(new Vector3(swipeGesture.VelocityX, swipeGesture.VelocityY, Camera.main.nearClipPlane));
        //    Vector3 velocity = (end - origin);
        //    Vector2 force = velocity * 500.0f;

        //    foreach (RaycastHit2D h in collisions)
        //    {
        //        h.rigidbody.AddForceAtPosition(force, h.point);
        //    }
        //}
    //}



    //--------------------------------
    //private void RotateGestureCallback(GestureRecognizer gesture)
    //{
    //    if (gesture.State == GestureRecognizerState.Executing)
    //    {
    //        //Earth.transform.Rotate(0.0f, 0.0f, rotateGesture.RotationRadiansDelta * Mathf.Rad2Deg);
    //        Debug.Log("Rotate");
    //    }

    //    Debug.Log("gesture.State == " + gesture.State);
    //}

    //private void CreateRotateGesture()
    //{
    //    rotateGesture = new RotateGestureRecognizer();
    //    rotateGesture.StateUpdated += RotateGestureCallback;
    //    FingersScript.Instance.AddGesture(rotateGesture);
    //}


    //------  长按    --------------------------------
    private void LongPressGestureCallback(GestureRecognizer gesture)
    {
        if (gesture.State == GestureRecognizerState.Began)
        {
            //DebugText("长按开始: {0}, {1}", gesture.FocusX, gesture.FocusY);
            BeginDrag(gesture.FocusX, gesture.FocusY);
        }
        else if (gesture.State == GestureRecognizerState.Executing)
        {
            //DebugText("长按移动: {0}, {1}", gesture.FocusX, gesture.FocusY);
            DragTo(gesture.FocusX, gesture.FocusY);
        }
        else if (gesture.State == GestureRecognizerState.Ended)
        {
            //DebugText("长按结束: {0}, {1}, delta: {2}, {3}", gesture.FocusX, gesture.FocusY, gesture.DeltaX, gesture.DeltaY);
            EndDrag(longPressGesture.VelocityX, longPressGesture.VelocityY);
        }

        //DebugText("gesture.State = " + gesture.State);
    }

    private void RemoveLongPressGesture()
    {
        longPressGesture.StateUpdated -= LongPressGestureCallback;
        FingersScript.Instance.RemoveGesture(longPressGesture);
    }

    /// <summary>
    /// 长按手势识别器(拖拽)
    /// </summary>
    private void CreateLongPressGesture()
    {
        longPressGesture = new LongPressGestureRecognizer();
        longPressGesture.MaximumNumberOfTouchesToTrack = 1;
        //按住到可以移动间隔时间
        longPressGesture.MinimumDurationSeconds = 0.1f;
        longPressGesture.StateUpdated += LongPressGestureCallback;
        FingersScript.Instance.AddGesture(longPressGesture);
    }

    private void BeginDrag(float screenX, float screenY)
    {
        m_OldFingerPos = new Vector2(screenX, screenY);

        Debug.Log("Begin Drag");

        // Vector3 pos = new Vector3(screenX, screenY, 0.0f);
        // pos = Camera.main.ScreenToWorldPoint(pos);
        // RaycastHit2D hit = Physics2D.CircleCast(pos, 10.0f, Vector2.zero);
        // if (hit.transform != null && hit.transform.gameObject.name == "Asteroid")
        // {
        //     draggingAsteroid = hit.transform.gameObject;
        //     draggingAsteroid.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        //     draggingAsteroid.GetComponent<Rigidbody2D>().angularVelocity = 0.0f;
        // }
        // else
        // {
        //     longPressGesture.Reset();
        // }
    }

    private void DragTo(float screenX, float screenY)
    {
        Vector2 fingerPos = new Vector2(screenX, screenY);
        m_Dir = fingerPos - m_OldFingerPos;
        m_OldFingerPos.Set(m_Dir.x, m_Dir.y);
        Debug.Log("m_Dir.x = " + m_Dir.x + ", mDir.y = " + m_Dir.y);
        if (m_Dir.x == 0 && m_Dir.y == 0)
        {
            return;
        }

        if (m_Dir.y < m_Dir.x && m_Dir.y > -m_Dir.x)
        {
            //向左
            Debug.Log("向左");
            CameraCtrl_1.Instance.SetCameraRotate(0);
        }
        else if (m_Dir.y > m_Dir.x && m_Dir.y < -m_Dir.x)
        {
            //向右
            Debug.Log("向右");
            CameraCtrl_1.Instance.SetCameraRotate(1);
        }
        else if (m_Dir.y > m_Dir.x && m_Dir.y > -m_Dir.x)
        {
            //向上
            Debug.Log("向上");
            CameraCtrl_1.Instance.SetCameraUpAndDown(0);
        }
        else
        {
            //向下
            Debug.Log("向下");
            CameraCtrl_1.Instance.SetCameraUpAndDown(1);
        }

    }

    private void EndDrag(float velocityXScreen, float velocityYScreen)
    {
        Debug.Log("End Drag");

    }

}
