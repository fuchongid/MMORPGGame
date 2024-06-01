using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Editor.Component
{
    public static class CreateComponent
    {
        /// <summary>
        /// 创建文本组件
        /// </summary>
        [MenuItem("GameObject/UI/Text")]
        public static void CreateText()
        {
            if (Selection.activeGameObject)
            {
                if (Selection.activeGameObject.GetComponentInParent<Canvas>() != null)
                {
                    GameObject go = new GameObject("Text", typeof(Text));
                    go.GetComponent<Text>().raycastTarget = false;
                    go.transform.SetParent(Selection.activeTransform);
                    go.transform.localScale = Vector3.one;
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.layer = go.transform.parent.gameObject.layer;
                    go.transform.GetComponent<Text>().text = "Text";

                }
            }

        }


    
    }
}
