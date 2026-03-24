using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

namespace LevelCreator
{
    /// <summary>
    /// 场景内容对比工具 - 比对现有场景和编辑器生成的场景
    /// </summary>
    public class SceneComparisonReport
    {
        [MenuItem("Tools/Nut And Bolt/场景内容对比")]
        public static void CompareSceneContent()
        {
            string report = GenerateComparisonReport();
            ShowReportWindow(report);
        }

        public static string GenerateComparisonReport()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("=== 场景内容对比报告 ===\n");

            // 获取当前打开的场景
            Scene currentScene = EditorSceneManager.GetActiveScene();

            sb.AppendLine($"当前场景: {currentScene.name}");
            sb.AppendLine($"路径: {currentScene.path}\n");

            // 获取所有根GameObject
            GameObject[] rootObjects = currentScene.GetRootGameObjects();
            List<string> rootNames = rootObjects.Select(go => go.name).OrderBy(n => n).ToList();

            sb.AppendLine($"--- 根GameObject列表 (共{rootNames.Count}个) ---");
            foreach (string name in rootNames)
            {
                sb.AppendLine($"  - {name}");
            }

            sb.AppendLine("\n--- 详细GameObject结构 ---");

            // 分析每个根对象
            foreach (GameObject root in rootObjects.OrderBy(go => go.name))
            {
                AnalyzeGameObject(root, 0, sb);
            }

            sb.AppendLine("\n=== LevelGenerator.cs 生成的内容 ===");
            sb.AppendLine("\n应该生成的GameObject:");
            sb.AppendLine("  1. GameManager (GameObject + GameManager组件)");
            sb.AppendLine("  2. LevelManager (GameObject + LevelManager组件)");
            sb.AppendLine("  3. TransferData (GameObject + TransferData组件)");
            sb.AppendLine("  4. SoundManager (GameObject + SoundManager组件)");
            sb.AppendLine("  5. Canvas (从预制体实例化)");
            sb.AppendLine("  6. Pole 0, Pole 1, ... (从Container预制体实例化)");

            sb.AppendLine("\n=== 对比分析 ===\n");
            sb.AppendLine(CompareWithExpected(rootObjects));

            return sb.ToString();
        }

        private static void AnalyzeGameObject(GameObject obj, int indent, System.Text.StringBuilder sb)
        {
            string indentStr = new string(' ', indent * 2);

            // 基本信息
            sb.AppendLine($"{indentStr}+ {obj.name}");
            sb.AppendLine($"{indentStr}  Components: {string.Join(", ", GetComponentsNames(obj))}");

            // 子对象
            if (obj.transform.childCount > 0)
            {
                foreach (Transform child in obj.transform)
                {
                    AnalyzeGameObject(child.gameObject, indent + 1, sb);
                }
            }
        }

        private static List<string> GetComponentsNames(GameObject obj)
        {
            List<string> names = new List<string>();
            Component[] components = obj.GetComponents<Component>();

            foreach (Component comp in components)
            {
                if (comp == null) continue;
                string typeName = comp.GetType().Name;
                if (typeName != "Transform") // Transform是默认的，不列出
                {
                    names.Add(typeName);
                }
            }

            return names;
        }

        private static string CompareWithExpected(GameObject[] rootObjects)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            // 应该有的对象
            Dictionary<string, bool> expectedObjects = new Dictionary<string, bool>
            {
                {"GameManager", false},
                {"LevelManager", false},
                {"TransferData", false},
                {"SoundManager", false},
                {"Canvas", false},
                {"Main Camera", false},
                {"Directional Light", false},
                {"EventSystem", false}
            };

            // 检查存在的对象
            Dictionary<string, GameObject> actualObjects = new Dictionary<string, GameObject>();
            foreach (GameObject obj in rootObjects)
            {
                actualObjects[obj.name] = obj;
                if (expectedObjects.ContainsKey(obj.name))
                {
                    expectedObjects[obj.name] = true;
                }
            }

            // 检查缺失的对象
            sb.AppendLine("✅ 存在的对象:");
            foreach (var pair in expectedObjects.Where(p => p.Value))
            {
                GameObject obj = actualObjects[pair.Key];
                string components = string.Join(", ", GetComponentsNames(obj));
                sb.AppendLine($"  ✓ {pair.Key} (组件: {components})");
            }

            sb.AppendLine("\n❌ 缺失的对象:");
            foreach (var pair in expectedObjects.Where(p => !p.Value))
            {
                sb.AppendLine($"  ✗ {pair.Key}");
                if (pair.Key == "TransferData")
                {
                    sb.AppendLine($"    说明: LevelGenerator.cs第103-105行会创建此对象");
                }
                if (pair.Key == "SoundManager")
                {
                    sb.AppendLine($"    说明: LevelGenerator.cs第107-109行会创建此对象");
                }
            }

            sb.AppendLine("\n⚠️ 额外的对象（编辑器未生成）:");
            foreach (string name in actualObjects.Keys)
            {
                if (!expectedObjects.ContainsKey(name))
                {
                    sb.AppendLine($"  + {name}");
                }
            }

            // 检查杆子
            sb.AppendLine("\n📊 杆子检查:");
            var poles = rootObjects.Where(go => go.name.StartsWith("Pole ")).ToList();
            if (poles.Count > 0)
            {
                sb.AppendLine($"  共找到 {poles.Count} 个杆子:");
                foreach (var pole in poles)
                {
                    PoleScript script = pole.GetComponent<PoleScript>();
                    if (script != null)
                    {
                        sb.AppendLine($"    - {pole.name}: {script.FilledPoleCount}/{script.PoleCount} 环, {(script.Blocked ? "阻塞" : "未阻塞")}");
                    }
                    else
                    {
                        sb.AppendLine($"    - {pole.name}: ⚠️ 缺少PoleScript组件!");
                    }
                }
            }
            else
            {
                sb.AppendLine("  未找到杆子对象");
            }

            return sb.ToString();
        }

        private static void ShowReportWindow(string content)
        {
            // 创建一个简单的文本显示窗口
            EditorWindow window = EditorWindow.GetWindow<SceneComparisonReportWindow>("场景对比报告");
            (window as SceneComparisonReportWindow).SetContent(content);
        }

        private class SceneComparisonReportWindow : EditorWindow
        {
            private string content = "";
            private Vector2 scrollPosition;

            public void SetContent(string text)
            {
                content = text;
            }

            private void OnGUI()
            {
                if (GUILayout.Button("复制到剪贴板"))
                {
                    GUIUtility.systemCopyBuffer = content;
                    Debug.Log("报告已复制到剪贴板");
                }

                EditorGUILayout.Space();

                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
                EditorGUILayout.TextArea(content, GUILayout.ExpandHeight(true), GUILayout.ExpandWidth(true));
                EditorGUILayout.EndScrollView();
            }
        }
    }
}
