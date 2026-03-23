using UnityEngine;
using UnityEditor;
using System.IO;

namespace LevelCreator
{
    /// <summary>
    /// 关卡编辑器初始化工具
    /// </summary>
    public class LevelCreatorSetup : EditorWindow
    {
        [MenuItem("Tools/Nut And Bolt/初始化编辑器")]
        public static void InitializeLevelCreator()
        {
            // 创建Resources文件夹（如果不存在）
            string resourcesPath = "Assets/Resources";
            if (!Directory.Exists(resourcesPath))
            {
                Directory.CreateDirectory(resourcesPath);
                AssetDatabase.Refresh();
            }

            // 创建LevelCreator子文件夹
            string levelCreatorPath = Path.Combine(resourcesPath, "LevelCreator");
            if (!Directory.Exists(levelCreatorPath))
            {
                Directory.CreateDirectory(levelCreatorPath);
                AssetDatabase.Refresh();
            }

            // 创建PrefabReferences资源
            string assetPath = Path.Combine(levelCreatorPath, "PrefabReferences.asset").Replace("\\", "/");

            PrefabReferences references = AssetDatabase.LoadAssetAtPath<PrefabReferences>(assetPath);
            if (references == null)
            {
                references = ScriptableObject.CreateInstance<PrefabReferences>();

                // 设置默认路径（用户需要根据实际项目修改）
                references.containerPrefabPath = "Assets/prefab/Container.prefab";
                references.canvasPrefabPath = "Assets/prefab/Canvas.prefab";
                references.ringRedPath = "Assets/prefab/Level 1/Rings Red.prefab";
                references.ringGreenPath = "Assets/prefab/Level 1/Rings Green.prefab";
                references.ringBluePath = "Assets/prefab/Level 1/Rings Blue.prefab";
                references.ringYellowPath = "Assets/prefab/Level 1/Rings Yellow.prefab";
                references.ringPinkPath = "Assets/prefab/Level 1/Rings Pink.prefab";
                references.ringPurplePath = "Assets/prefab/Level 1/Rings Purple.prefab";
                references.ringSkyBluePath = "Assets/prefab/Level 1/Rings SkyBlue.prefab";
                references.ringGoldPath = "Assets/prefab/Level 1/Rings Gold.prefab";
                references.ringDarkGreenPath = "Assets/prefab/Level 1/Rings DarkGreen.prefab";
                references.ringSilverPath = "Assets/prefab/Level 1/Rings Silver.prefab";

                AssetDatabase.CreateAsset(references, assetPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log($"关卡编辑器配置已创建: {assetPath}");
                EditorUtility.DisplayDialog("初始化完成",
                    $"预制体配置资源已创建!\n\n路径: {assetPath}\n\n请在Inspector中配置正确的预制体路径。",
                    "确定");

                // 选中并ping新创建的资源
                Selection.activeObject = references;
                EditorGUIUtility.PingObject(references);
            }
            else
            {
                Debug.LogWarning("关卡编辑器配置已存在");
                EditorUtility.DisplayDialog("配置已存在",
                    $"预制体配置资源已存在!\n\n路径: {assetPath}\n\n请在Inspector中检查配置。",
                    "确定");

                Selection.activeObject = references;
                EditorGUIUtility.PingObject(references);
            }
        }

        [MenuItem("Tools/Nut And Bolt/打开预制体配置")]
        public static void OpenPrefabReferences()
        {
            string assetPath = "Assets/Resources/LevelCreator/PrefabReferences.asset";
            PrefabReferences references = AssetDatabase.LoadAssetAtPath<PrefabReferences>(assetPath);

            if (references != null)
            {
                Selection.activeObject = references;
                EditorGUIUtility.PingObject(references);
            }
            else
            {
                if (EditorUtility.DisplayDialog("配置不存在",
                    "预制体配置资源不存在。\n\n是否现在创建？", "是", "否"))
                {
                    InitializeLevelCreator();
                }
            }
        }
    }
}
