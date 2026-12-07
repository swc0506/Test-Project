/*---------------------------------------------------------------------------------------------------------------------------------------------
*
* Title: ZMAssetFrameWork
*
* Description: 可视化多模块打包器、多模块热更、多线程下载、多版本热更、多版本回退、加密、解密、内嵌、解压、内存引用计数、大型对象池、AssetBundle加载、Editor加载
*
* Author: 铸梦xy
*
* Date: 2023.4.13
*
* Modify: 
------------------------------------------------------------------------------------------------------------------------------------------------*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using ZM.AssetFrameWork;
public class BuildBundleWindow : BundleBehaviour
{
    protected string[] buildButtonsNameArr = new string[] { "打包资源", "内嵌资源" };
    public override void Initzation()
    {
        base.Initzation();
    }

    /// <summary>
    /// 绘制添加资源模块的按钮
    /// </summary>
    public override void DrawAddModuleButton()
    {
        base.DrawAddModuleButton();

        GUIContent addContent = EditorGUIUtility.IconContent("CollabCreate Icon".Trim(), "");
        if (GUILayout.Button(addContent, GUILayout.Width(130), GUILayout.Height(170)))
        {
            //TODO  编写添加模块的代码
            BundleModuleConfig.ShowWindow("");
        }
    }

    public override void DrawBuildButtons()
    {
        base.DrawBuildButtons();
        GUILayout.BeginArea(new Rect(0, 555, 800, 600));

        GUILayout.BeginHorizontal();

        for (int i = 0; i < buildButtonsNameArr.Length; i++)
        {
            GUIStyle style = UnityEditorUility.GetGUIStyle("PreButtonBlue");
            if (style == null)
            {
                style = GUI.skin.button;
            }
            //复制一份样式再改，避免直接修改皮肤里的共享GUIStyle
            style = new GUIStyle(style);
            style.fixedHeight = 55;

            if (GUILayout.Button(buildButtonsNameArr[i],style,GUILayout.Height(400)))
            {
                //注意：打包和内嵌都会调用 AssetDatabase.Refresh、BuildPipeline.BuildAssetBundles、
                //EditorUtility.DisplayDialog 等重操作，绝对不能在当前这次 OnGUI 绘制里面同步执行。
                //这些操作会打断 GUILayout 的布局栈，等到下面执行 GUILayout.EndArea() 时就会抛出
                //InvalidOperationException: Stack empty（即本次报错）。
                //统一延迟到当前 GUI 事件结束之后再执行。
                if (i==0)
                {
                    //打包AssetBundle按钮事件
                    EditorApplication.delayCall += BuildBundle;
                }
                else
                {
                    EditorApplication.delayCall += CopyBundleToStreamingAssetsPath;
                }
            }
        }

        //打包图标绘制完成
        GUI.DrawTexture(new Rect(130,13,30,30),EditorGUIUtility.IconContent(curPlatfam).image);
        //内嵌资源图标绘制完成
        GUI.DrawTexture(new Rect(545, 13, 30, 30), EditorGUIUtility.IconContent("SceneSet Icon").image);

        GUILayout.EndHorizontal();

        GUILayout.EndArea();
    }

    public override void BuildBundle()
    {
        base.BuildBundle();
        foreach (var item in moduleDataList)
        {
            if (item.isBuild)
            {
                BuildBundleCompiler.BuildAssetBundle(item);
            }
        }
    }

    /// <summary>
    /// 内嵌资源
    /// </summary>
    public void CopyBundleToStreamingAssetsPath()
    {
        foreach (var item in moduleDataList)
        {
            if (item.isBuild)
            {
                BuildBundleCompiler.CopyBundleToStramingAssets(item);
            }
        }
    }
}
