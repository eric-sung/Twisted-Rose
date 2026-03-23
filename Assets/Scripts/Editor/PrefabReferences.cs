using UnityEngine;
using UnityEditor;

namespace LevelCreator
{
    /// <summary>
    /// 预制体路径配置 - 用于手动配置预制体路径
    /// </summary>
    public class PrefabReferences : ScriptableObject
    {
        private static PrefabReferences _instance;
        public static PrefabReferences instance
        {
            get
            {
                if (_instance == null)
                {
                    // 从Resources文件夹加载
                    _instance = Resources.Load<PrefabReferences>("LevelCreator/PrefabReferences");
                    if (_instance == null)
                    {
                        Debug.LogWarning("PrefabReferences not found in Resources/LevelCreator/. Please create it first.");
                    }
                }
                return _instance;
            }
        }

        [Header("杆子预制体")]
        [Tooltip("杆子容器预制体")]
        public string containerPrefabPath = "Assets/prefab/Container.prefab";

        [Header("UI预制体")]
        [Tooltip("UI画布预制体")]
        public string canvasPrefabPath = "Assets/prefab/Canvas.prefab";

        [Header("环预制体路径")]
        [Tooltip("红色环预制体路径")]
        public string ringRedPath = "Assets/prefab/Level 1/Rings Red.prefab";
        [Tooltip("绿色环预制体路径")]
        public string ringGreenPath = "Assets/prefab/Level 1/Rings Green.prefab";
        [Tooltip("蓝色环预制体路径")]
        public string ringBluePath = "Assets/prefab/Level 1/Rings Blue.prefab";
        [Tooltip("黄色环预制体路径")]
        public string ringYellowPath = "Assets/prefab/Level 1/Rings Yellow.prefab";
        [Tooltip("粉色环预制体路径")]
        public string ringPinkPath = "Assets/prefab/Level 1/Rings Pink.prefab";
        [Tooltip("紫色环预制体路径")]
        public string ringPurplePath = "Assets/prefab/Level 1/Rings Purple.prefab";
        [Tooltip("天蓝色环预制体路径")]
        public string ringSkyBluePath = "Assets/prefab/Level 1/Rings SkyBlue.prefab";
        [Tooltip("金色环预制体路径")]
        public string ringGoldPath = "Assets/prefab/Level 1/Rings Gold.prefab";
        [Tooltip("深绿色环预制体路径")]
        public string ringDarkGreenPath = "Assets/prefab/Level 1/Rings DarkGreen.prefab";
        [Tooltip("银色环预制体路径")]
        public string ringSilverPath = "Assets/prefab/Level 1/Rings Silver.prefab";

        /// <summary>
        /// 根据颜色获取环预制体路径
        /// </summary>
        public string GetRingPrefabPath(ColourEnum color)
        {
            switch (color)
            {
                case ColourEnum.Red:
                    return ringRedPath;
                case ColourEnum.Green:
                    return ringGreenPath;
                case ColourEnum.Blue:
                    return ringBluePath;
                case ColourEnum.Yellow:
                    return ringYellowPath;
                case ColourEnum.Pink:
                    return ringPinkPath;
                case ColourEnum.Violet:
                case ColourEnum.Purple:
                    return ringPurplePath;
                case ColourEnum.SkyBlue:
                    return ringSkyBluePath;
                case ColourEnum.Gold:
                    return ringGoldPath;
                case ColourEnum.DarkGreen:
                    return ringDarkGreenPath;
                case ColourEnum.Silver:
                    return ringSilverPath;
                default:
                    Debug.LogWarning($"未配置颜色 {color} 的预制体路径");
                    return string.Empty;
            }
        }

        /// <summary>
        /// 验证所有预制体路径是否存在
        /// </summary>
        public bool ValidatePaths()
        {
            bool allValid = true;

            // 验证Container预制体
            if (string.IsNullOrEmpty(containerPrefabPath) || !AssetDatabase.LoadAssetAtPath<GameObject>(containerPrefabPath))
            {
                Debug.LogError($"Container预制体路径无效: {containerPrefabPath}");
                allValid = false;
            }

            // 验证Canvas预制体
            if (string.IsNullOrEmpty(canvasPrefabPath) || !AssetDatabase.LoadAssetAtPath<GameObject>(canvasPrefabPath))
            {
                Debug.LogError($"Canvas预制体路径无效: {canvasPrefabPath}");
                allValid = false;
            }

            // 验证所有环预制体
            foreach (ColourEnum color in System.Enum.GetValues(typeof(ColourEnum)))
            {
                if (color == ColourEnum.black) continue; // 跳过黑色（用于隐藏）

                string path = GetRingPrefabPath(color);
                if (string.IsNullOrEmpty(path) || !AssetDatabase.LoadAssetAtPath<GameObject>(path))
                {
                    Debug.LogError($"环预制体路径无效: {color} -> {path}");
                    allValid = false;
                }
            }

            return allValid;
        }

        /// <summary>
        /// 获取Container预制体
        /// </summary>
        public GameObject GetContainerPrefab()
        {
            if (string.IsNullOrEmpty(containerPrefabPath))
            {
                Debug.LogError("Container预制体路径未配置");
                return null;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(containerPrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"无法加载Container预制体: {containerPrefabPath}");
            }
            return prefab;
        }

        /// <summary>
        /// 获取Canvas预制体
        /// </summary>
        public GameObject GetCanvasPrefab()
        {
            if (string.IsNullOrEmpty(canvasPrefabPath))
            {
                Debug.LogError("Canvas预制体路径未配置");
                return null;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(canvasPrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"无法加载Canvas预制体: {canvasPrefabPath}");
            }
            return prefab;
        }

        /// <summary>
        /// 获取环预制体
        /// </summary>
        public GameObject GetRingPrefab(ColourEnum color)
        {
            string path = GetRingPrefabPath(color);
            if (string.IsNullOrEmpty(path))
            {
                Debug.LogError($"环预制体路径未配置: {color}");
                return null;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"无法加载环预制体: {color} -> {path}");
            }
            return prefab;
        }
    }
}
