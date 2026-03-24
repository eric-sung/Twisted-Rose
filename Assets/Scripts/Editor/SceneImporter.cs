using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

namespace LevelCreator
{
    /// <summary>
    /// 场景导入器 - 从现有场景逆向生成LevelConfig
    /// </summary>
    public class SceneImporter
    {
        /// <summary>
        /// 从当前打开的场景导入配置
        /// </summary>
        public static LevelConfig ImportFromCurrentScene()
        {
            Scene currentScene = EditorSceneManager.GetActiveScene();
            return ImportFromScene(currentScene.path);
        }

        /// <summary>
        /// 从指定场景文件导入配置
        /// </summary>
        public static LevelConfig ImportFromScene(string scenePath)
        {
            if (string.IsNullOrEmpty(scenePath))
            {
                Debug.LogError("场景路径为空");
                return null;
            }

            // 保存当前场景
            bool currentSceneModified = EditorSceneManager.GetActiveScene().isDirty;
            string previousScenePath = EditorSceneManager.GetActiveScene().path;

            try
            {
                // 打开目标场景
                Scene targetScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

                // 创建配置对象
                LevelConfig config = ScriptableObject.CreateInstance<LevelConfig>();

                // 设置场景名称和路径
                config.levelName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                config.scenePath = System.IO.Path.GetDirectoryName(scenePath).Replace('\\', '/');

                // 查找所有PoleScript对象
                PoleScript[] poleScripts = GameObject.FindObjectsOfType<PoleScript>();

                if (poleScripts.Length == 0)
                {
                    Debug.LogWarning($"场景中没有找到PoleScript对象: {scenePath}");
                    return null;
                }

                // 按名称排序（Pole 0, Pole 1, ...）
                var sortedPoles = poleScripts
                    .OrderBy(p => p.name, new PoleNameComparer())
                    .ToArray();

                // 检测是否使用了特殊功能
                bool hasHiddenRings = false;
                bool hasBlockedPoles = false;

                // 导入每个杆子的配置
                foreach (PoleScript poleScript in sortedPoles)
                {
                    PoleConfiguration poleConfig = ImportPoleConfiguration(poleScript);

                    if (poleConfig == null)
                        continue;

                    // 检测特殊功能
                    if (!hasHiddenRings)
                    {
                        hasHiddenRings = poleConfig.rings.Any(r => r.isHidden);
                    }

                    if (!hasBlockedPoles)
                    {
                        hasBlockedPoles = poleConfig.isBlocked;
                    }

                    config.poles.Add(poleConfig);
                }

                // 设置检测到的功能
                config.useHiddenRings = hasHiddenRings;
                config.useBlockedPoles = hasBlockedPoles;
                config.autoAddToBuildSettings = true;

                Debug.Log($"成功从场景导入配置: {scenePath}\n" +
                         $"- 杆子数量: {config.poles.Count}\n" +
                         $"- 环总数: {config.GetTotalRingCount()}\n" +
                         $"- 颜色数量: {config.GetColorCount()}\n" +
                         $"- 隐藏环: {hasHiddenRings}\n" +
                         $"- 阻塞杆子: {hasBlockedPoles}");

                return config;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"导入场景时出错: {e.Message}\n{e.StackTrace}");
                return null;
            }
            finally
            {
                // 恢复之前的场景（如果需要）
                if (!string.IsNullOrEmpty(previousScenePath) && previousScenePath != scenePath)
                {
                    EditorSceneManager.OpenScene(previousScenePath);
                }
            }
        }

        /// <summary>
        /// 从PoleScript导入杆子配置
        /// </summary>
        private static PoleConfiguration ImportPoleConfiguration(PoleScript poleScript)
        {
            if (poleScript == null)
                return null;

            PoleConfiguration config = new PoleConfiguration();

            // 导入位置
            config.position = poleScript.transform.position;

            // 导入容量
            config.poleCapacity = poleScript.PoleCount > 0 ? poleScript.PoleCount : 4;

            // 导入阻塞信息
            config.isBlocked = poleScript.Blocked;
            config.blockedIndex = poleScript.blocked_index;

            // 查找连接的杆子索引
            if (poleScript.Blocked && poleScript.BlockConnectedPole != null)
            {
                PoleScript connectedPole = poleScript.BlockConnectedPole.GetComponent<PoleScript>();
                if (connectedPole != null)
                {
                    PoleScript[] allPoles = GameObject.FindObjectsOfType<PoleScript>();
                    for (int i = 0; i < allPoles.Length; i++)
                    {
                        if (allPoles[i] == connectedPole)
                        {
                            config.connectedPoleIndex = i;
                            break;
                        }
                    }
                }
            }

            // 导入环的配置
            if (poleScript.Rings != null)
            {
                foreach (GameObject ringObj in poleScript.Rings)
                {
                    if (ringObj == null)
                        continue;

                    Ring_Movement ringMovement = ringObj.GetComponent<Ring_Movement>();
                    if (ringMovement != null)
                    {
                        RingConfig ringConfig = new RingConfig(
                            ringMovement.Colour,
                            ringMovement.BLACKRING  // isHidden
                        );
                        config.rings.Add(ringConfig);
                    }
                }
            }

            return config;
        }

        /// <summary>
        /// 从场景导入并保存为配置文件
        /// </summary>
        public static bool ImportAndSaveScene(string scenePath, out string savedAssetPath)
        {
            savedAssetPath = string.Empty;

            LevelConfig config = ImportFromScene(scenePath);
            if (config == null)
            {
                return false;
            }

            // 生成保存路径
            string directory = System.IO.Path.GetDirectoryName(scenePath);
            string levelName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            string assetPath = System.IO.Path.Combine(directory, levelName + "_Config.asset").Replace('\\', '/');

            // 检查文件是否已存在
            if (System.IO.File.Exists(assetPath))
            {
                if (!EditorUtility.DisplayDialog(
                    "文件已存在",
                    $"配置文件已存在:\n{assetPath}\n\n是否覆盖？",
                    "覆盖", "取消"))
                {
                    return false;
                }
            }

            // 保存配置
            AssetDatabase.CreateAsset(config, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            savedAssetPath = assetPath;
            Debug.Log($"配置已保存到: {assetPath}");

            return true;
        }

        /// <summary>
        /// 杆子名称比较器（用于排序Pole 0, Pole 1, Pole 2等）
        /// </summary>
        private class PoleNameComparer : IComparer<string>
        {
            public int Compare(string x, string y)
            {
                int numX = ExtractNumber(x);
                int numY = ExtractNumber(y);

                if (numX != numY)
                    return numX.CompareTo(numY);

                return string.Compare(x, y, System.StringComparison.Ordinal);
            }

            private int ExtractNumber(string name)
            {
                // 尝试从字符串中提取数字
                System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(name, @"\d+");
                if (match.Success)
                {
                    int result;
                    if (int.TryParse(match.Value, out result))
                        return result;
                }
                return int.MaxValue; // 没有数字的排到最后
            }
        }
    }
}
