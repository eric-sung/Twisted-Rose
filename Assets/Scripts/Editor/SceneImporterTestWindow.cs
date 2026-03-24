using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;

namespace LevelCreator
{
    /// <summary>
    /// 场景导入测试窗口 - 用于快速测试和验证导入功能
    /// </summary>
    public class SceneImporterTestWindow : EditorWindow
    {
        private Vector2 scrollPosition;
        private string testResult = "";

        [MenuItem("Tools/Nut And Bolt/测试导入功能")]
        public static void ShowWindow()
        {
            var window = GetWindow<SceneImporterTestWindow>("导入功能测试");
            window.minSize = new Vector2(500, 400);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("场景导入功能测试", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // 测试当前场景
            if (GUILayout.Button("测试导入当前打开的场景", GUILayout.Height(40)))
            {
                TestImportCurrentScene();
            }

            EditorGUILayout.Space();

            // 测试指定场景
            if (GUILayout.Button("测试导入指定场景文件", GUILayout.Height(40)))
            {
                TestImportSelectedScene();
            }

            EditorGUILayout.Space();

            // 批量测试
            if (GUILayout.Button("批量导入所有Level场景", GUILayout.Height(40)))
            {
                BatchImportAllLevels();
            }

            EditorGUILayout.Space();

            // 显示测试结果
            if (!string.IsNullOrEmpty(testResult))
            {
                EditorGUILayout.LabelField("测试结果:", EditorStyles.boldLabel);
                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
                EditorGUILayout.HelpBox(testResult, MessageType.Info);
                EditorGUILayout.EndScrollView();
            }
        }

        private void TestImportCurrentScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            testResult = $"正在测试场景: {scene.name}\n";

            var config = SceneImporter.ImportFromCurrentScene();
            if (config != null)
            {
                testResult += $"\n✅ 导入成功!\n";
                testResult += $"- 杆子数量: {config.poles.Count}\n";
                testResult += $"- 环总数: {config.GetTotalRingCount()}\n";
                testResult += $"- 颜色数量: {config.GetColorCount()}\n";
                testResult += $"- 隐藏环: {config.useHiddenRings}\n";
                testResult += $"- 阻塞杆子: {config.useBlockedPoles}\n";

                // 显示每个杆子的详细信息
                testResult += $"\n杆子详情:\n";
                for (int i = 0; i < config.poles.Count; i++)
                {
                    var pole = config.poles[i];
                    testResult += $"  Pole {i}: {pole.GetRingCount()}个环";
                    if (pole.isBlocked)
                        testResult += $" [阻塞@{pole.blockedIndex}]";
                    testResult += "\n";
                }
            }
            else
            {
                testResult += "\n❌ 导入失败!";
            }

            Repaint();
        }

        private void TestImportSelectedScene()
        {
            string path = EditorUtility.OpenFilePanel("选择测试场景", "Assets/Scenes", "unity");
            if (string.IsNullOrEmpty(path))
                return;

            string relativePath = path.Replace(Application.dataPath.Replace('/', '\\'), "Assets").Replace('\\', '/');
            testResult = $"正在测试场景: {System.IO.Path.GetFileNameWithoutExtension(path)}\n";

            var config = SceneImporter.ImportFromScene(relativePath);
            if (config != null)
            {
                testResult += $"\n✅ 导入成功!\n";
                testResult += $"- 杆子数量: {config.poles.Count}\n";
                testResult += $"- 环总数: {config.GetTotalRingCount()}\n";
                testResult += $"- 颜色数量: {config.GetColorCount()}\n";
                testResult += $"- 隐藏环: {config.useHiddenRings}\n";
                testResult += $"- 阻塞杆子: {config.useBlockedPoles}\n";
            }
            else
            {
                testResult += "\n❌ 导入失败!";
            }

            Repaint();
        }

        private void BatchImportAllLevels()
        {
            testResult = "正在批量导入场景...\n\n";

            // 查找所有Level场景
            string[] sceneGuids = AssetDatabase.FindAssets("Level", new[] { "Assets/Scenes" });
            var levelScenes = sceneGuids
                .Select(g => AssetDatabase.GUIDToAssetPath(g))
                .Where(p => p.EndsWith(".unity") && System.IO.Path.GetFileNameWithoutExtension(p).StartsWith("Level"))
                .OrderBy(p => ExtractLevelNumber(p))
                .ToArray();

            testResult += $"找到 {levelScenes.Length} 个Level场景\n\n";

            int successCount = 0;
            int failCount = 0;

            foreach (string scenePath in levelScenes)
            {
                var config = SceneImporter.ImportFromScene(scenePath);
                if (config != null)
                {
                    successCount++;
                    testResult += $"✅ {System.IO.Path.GetFileNameWithoutExtension(scenePath)}: " +
                                $"{config.poles.Count}杆子, {config.GetTotalRingCount()}环\n";
                }
                else
                {
                    failCount++;
                    testResult += $"❌ {System.IO.Path.GetFileNameWithoutExtension(scenePath)}: 导入失败\n";
                }
            }

            testResult += $"\n统计:\n";
            testResult += $"- 成功: {successCount}\n";
            testResult += $"- 失败: {failCount}\n";

            Repaint();
        }

        private int ExtractLevelNumber(string path)
        {
            string filename = System.IO.Path.GetFileNameWithoutExtension(path);
            var match = System.Text.RegularExpressions.Regex.Match(filename, @"\d+");
            if (match.Success && int.TryParse(match.Value, out int number))
            {
                return number;
            }
            return int.MaxValue;
        }
    }
}
