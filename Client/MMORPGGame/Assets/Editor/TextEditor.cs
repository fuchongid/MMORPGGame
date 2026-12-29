
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

//TextComp类的检视面板（Inspector）绘制器
[CustomEditor(typeof(TextComp), true)]
public class TextEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        TextComp comp = base.target as TextComp;

        int valueIndex = 0, index = 0;

        //模块
        List<string> models = LanguageDBModel.Instance.GetModels();
        valueIndex = models.IndexOf(comp.Model);

        index = EditorGUILayout.Popup("模块", valueIndex, models.ToArray(), new GUILayoutOption[0]);

        if(valueIndex != index)
        {
            //进行了选择操作
            comp.Model = models[index];

            //通知面板值改变了
            EditorUtility.SetDirty(base.target);
            //通知unity改变了
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

            comp.Refresh();
        }

        //key
        List<string> keys = LanguageDBModel.Instance.GetKeysByModel(comp.Model);
        valueIndex = keys.IndexOf(comp.Key); 

        index = EditorGUILayout.Popup("Key", valueIndex, keys.ToArray(), new GUILayoutOption[0]);

        if (valueIndex != index)
        {
            //进行了选择操作
            comp.Key = keys[index];

            //通知面板值改变了
            EditorUtility.SetDirty(base.target);
            //通知unity改变了
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

            comp.Refresh();
        }

    }
}
