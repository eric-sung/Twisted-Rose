using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace LevelCreator
{
    /// <summary>
    /// 关卡编辑器主窗口
    /// </summary>
    public class LevelCreatorWindow : EditorWindow
    {
        // 当前配置
        private LevelConfig currentConfig;

        // UI状态
        private Vector2 scrollPosition;
        private int selectedPoleIndex = -1;
        private string newSceneName = "Level 41";
        private string scenePath = "Assets/Scenes/";

        // 3D预览
        private PolePreviewRenderer previewRenderer = new PolePreviewRenderer();

        [MenuItem("Tools/Nut And Bolt/关卡编辑器")]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelCreatorWindow>("关卡编辑器");
            window.minSize = new Vector2(500, 600);
        }

        private void OnEnable()
        {
            // 窗口启用时初始化
            if (currentConfig == null)
            {
                CreateNewConfig();
            }

            // 初始化预览
            previewRenderer.Initialize();
        }

        private void OnDisable()
        {
            // 清理预览资源
            previewRenderer.Cleanup();
        }

        /// <summary>
        /// 创建新的配置
        /// </summary>
        private void CreateNewConfig()
        {
            currentConfig = ScriptableObject.CreateInstance<LevelConfig>();
            currentConfig.levelName = newSceneName;
            currentConfig.scenePath = scenePath;
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Nut And Bolt 关卡编辑器", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // 顶部工具栏
            DrawToolbar();
            EditorGUILayout.Space();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            // 关卡设置区域
            DrawLevelSettings();
            EditorGUILayout.Space();

            // 杆子管理区域
            DrawPoleManagement();
            EditorGUILayout.Space();

            // 选中杆子配置区域
            if (selectedPoleIndex >= 0 && selectedPoleIndex < currentConfig.poles.Count)
            {
                DrawSelectedPoleConfiguration();
                EditorGUILayout.Space();

                // 3D预览区域
                Draw3DPreview();
                EditorGUILayout.Space();
            }

            // 难度评估区域（暂时显示基本信息）
            DrawDifficultyInfo();

            EditorGUILayout.EndScrollView();
        }

        /// <summary>
        /// 绘制工具栏
        /// </summary>
        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("验证配置", GUILayout.Width(100)))
            {
                ValidateConfig();
            }

            if (GUILayout.Button("保存配置", GUILayout.Width(100)))
            {
                SaveConfig();
            }

            if (GUILayout.Button("加载配置", GUILayout.Width(100)))
            {
                LoadConfig();
            }

            if (GUILayout.Button("生成关卡", GUILayout.Width(100)))
            {
                GenerateLevel();
            }

            if (GUILayout.Button("打开场景", GUILayout.Width(100)))
            {
                OpenScene();
            }

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("重置", GUILayout.Width(60)))
            {
                if (EditorUtility.DisplayDialog("重置", "确定要重置所有配置吗？", "确定", "取消"))
                {
                    CreateNewConfig();
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// 绘制关卡设置
        /// </summary>
        private void DrawLevelSettings()
        {
            EditorGUILayout.LabelField("关卡设置", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // 关卡名称
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("关卡名称:", GUILayout.Width(80));
            newSceneName = EditorGUILayout.TextField(newSceneName);
            EditorGUILayout.EndHorizontal();

            // 场景路径
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("场景路径:", GUILayout.Width(80));
            scenePath = EditorGUILayout.TextField(scenePath);
            EditorGUILayout.EndHorizontal();

            // 同步到配置
            if (currentConfig != null)
            {
                currentConfig.levelName = newSceneName;
                currentConfig.scenePath = scenePath;
            }

            EditorGUILayout.Space();

            // 特殊功能复选框
            currentConfig.useHiddenRings = EditorGUILayout.Toggle("启用隐藏环", currentConfig.useHiddenRings);
            currentConfig.useBlockedPoles = EditorGUILayout.Toggle("启用阻塞杆子", currentConfig.useBlockedPoles);
            currentConfig.autoAddToBuildSettings = EditorGUILayout.Toggle("自动添加到构建设置", currentConfig.autoAddToBuildSettings);

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制杆子管理
        /// </summary>
        private void DrawPoleManagement()
        {
            EditorGUILayout.LabelField("杆子管理", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // 按钮行
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("+ 添加杆子"))
            {
                AddPole();
            }

            if (GUILayout.Button("删除选中") && selectedPoleIndex >= 0)
            {
                RemoveSelectedPole();
            }

            if (GUILayout.Button("复制选中") && selectedPoleIndex >= 0)
            {
                DuplicateSelectedPole();
            }

            if (GUILayout.Button("自动布局"))
            {
                currentConfig.ApplyAutoLayout();
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // 杆子列表
            EditorGUILayout.LabelField("杆子列表:");
            if (currentConfig.poles.Count == 0)
            {
                EditorGUILayout.HelpBox("暂无杆子，点击\"添加杆子\"开始配置", MessageType.Info);
            }
            else
            {
                for (int i = 0; i < currentConfig.poles.Count; i++)
                {
                    var pole = currentConfig.poles[i];
                    bool isSelected = (i == selectedPoleIndex);

                    string poleInfo = string.Format("Pole {0} ({1:F1}, {2:F1}, {3:F1}) - {4}个环",
                        i, pole.position.x, pole.position.y, pole.position.z, pole.GetRingCount());

                    if (pole.isBlocked)
                    {
                        poleInfo += " [阻塞]";
                    }

                    EditorGUILayout.BeginHorizontal();
                    if (GUILayout.Button(isSelected ? "▼" : ">", GUILayout.Width(30)))
                    {
                        selectedPoleIndex = i;
                    }

                    EditorGUILayout.LabelField(poleInfo);
                    GUILayout.FlexibleSpace();
                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制选中杆子的配置
        /// </summary>
        private void DrawSelectedPoleConfiguration()
        {
            var pole = currentConfig.poles[selectedPoleIndex];

            EditorGUILayout.LabelField($"选中杆子配置 (Pole {selectedPoleIndex})", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // 位置编辑
            EditorGUILayout.LabelField("位置:");
            pole.position = EditorGUILayout.Vector3Field("", pole.position);

            // 容量
            pole.poleCapacity = EditorGUILayout.IntField("容量:", pole.poleCapacity);

            EditorGUILayout.Space();

            // 阻塞设置（如果启用）
            if (currentConfig.useBlockedPoles)
            {
                EditorGUILayout.LabelField("阻塞设置:");
                pole.isBlocked = EditorGUILayout.Toggle("阻塞", pole.isBlocked);

                if (pole.isBlocked)
                {
                    pole.blockedIndex = EditorGUILayout.IntField("阻塞索引:", pole.blockedIndex);

                    // 连接的杆子选择
                    string[] poleOptions = new string[currentConfig.poles.Count + 1];
                    poleOptions[0] = "无";
                    for (int i = 0; i < currentConfig.poles.Count; i++)
                    {
                        poleOptions[i + 1] = $"Pole {i}";
                    }

                    int currentSelection = pole.connectedPoleIndex + 1;
                    int newSelection = EditorGUILayout.Popup("连接杆子:", currentSelection, poleOptions);
                    pole.connectedPoleIndex = newSelection - 1;
                }

                EditorGUILayout.Space();
            }

            // 环配置
            EditorGUILayout.LabelField("环配置:");

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("+ 添加环"))
            {
                AddRingToPole(pole);
            }

            if (GUILayout.Button("移除顶部") && pole.rings.Count > 0)
            {
                pole.rings.RemoveAt(pole.rings.Count - 1);
            }

            if (GUILayout.Button("清空"))
            {
                if (EditorUtility.DisplayDialog("清空", "确定要清空所有环吗？", "确定", "取消"))
                {
                    pole.rings.Clear();
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();

            // 环列表
            if (pole.rings.Count == 0)
            {
                EditorGUILayout.HelpBox("此杆子没有环", MessageType.Info);
            }
            else
            {
                EditorGUILayout.LabelField("环堆栈 (底→顶):");

                for (int i = 0; i < pole.rings.Count; i++)
                {
                    var ring = pole.rings[i];
                    EditorGUILayout.BeginHorizontal();

                    EditorGUILayout.LabelField($"[{i}]", GUILayout.Width(30));

                    // 颜色选择
                    ring.color = (ColourEnum)EditorGUILayout.EnumPopup(ring.color);

                    // 隐藏复选框（如果启用）
                    if (currentConfig.useHiddenRings)
                    {
                        ring.isHidden = EditorGUILayout.Toggle("隐藏", ring.isHidden, GUILayout.Width(50));
                    }

                    GUILayout.FlexibleSpace();

                    // 移动按钮
                    if (GUILayout.Button("↑", GUILayout.Width(25)) && i > 0)
                    {
                        var temp = pole.rings[i];
                        pole.rings[i] = pole.rings[i - 1];
                        pole.rings[i - 1] = temp;
                    }

                    if (GUILayout.Button("↓", GUILayout.Width(25)) && i < pole.rings.Count - 1)
                    {
                        var temp = pole.rings[i];
                        pole.rings[i] = pole.rings[i + 1];
                        pole.rings[i + 1] = temp;
                    }

                    if (GUILayout.Button("删除", GUILayout.Width(50)))
                    {
                        pole.rings.RemoveAt(i);
                        i--; // 调整索引
                    }

                    EditorGUILayout.EndHorizontal();
                }
            }

            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// 绘制难度信息
        /// </summary>
        private void DrawDifficultyInfo()
        {
            EditorGUILayout.LabelField("关卡信息", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            int totalRings = currentConfig.GetTotalRingCount();
            int colorCount = currentConfig.GetColorCount();
            int poleCount = currentConfig.poles.Count;

            EditorGUILayout.LabelField($"环总数: {totalRings}");
            EditorGUILayout.LabelField($"颜色数量: {colorCount}");
            EditorGUILayout.LabelField($"杆子数量: {poleCount}");

            EditorGUILayout.Space();

            // 使用难度评估系统
            var difficulty = LevelDifficultyEvaluator.EvaluateDifficulty(currentConfig);

            // 显示星级
            string stars = LevelDifficultyEvaluator.GetStarString(difficulty.starCount);
            EditorGUILayout.LabelField($"难度: {stars}");

            // 显示描述
            EditorGUILayout.LabelField($"评价: {difficulty.description}");

            // 显示分数（可选，用于调试）
            // EditorGUILayout.LabelField($"难度分数: {difficulty.difficultyScore:F1}/100");

            EditorGUILayout.EndVertical();
        }

        #region 操作方法

        /// <summary>
        /// 添加杆子
        /// </summary>
        private void AddPole()
        {
            PoleConfiguration newPole = new PoleConfiguration();
            // 应用自动布局位置
            int index = currentConfig.poles.Count;
            newPole.position = currentConfig.layoutStartPosition + Vector3.right * (index * currentConfig.poleSpacing);
            currentConfig.poles.Add(newPole);
            selectedPoleIndex = index;
        }

        /// <summary>
        /// 删除选中的杆子
        /// </summary>
        private void RemoveSelectedPole()
        {
            if (selectedPoleIndex >= 0 && selectedPoleIndex < currentConfig.poles.Count)
            {
                currentConfig.poles.RemoveAt(selectedPoleIndex);
                selectedPoleIndex = -1;
            }
        }

        /// <summary>
        /// 复制选中的杆子
        /// </summary>
        private void DuplicateSelectedPole()
        {
            if (selectedPoleIndex >= 0 && selectedPoleIndex < currentConfig.poles.Count)
            {
                var newPole = currentConfig.poles[selectedPoleIndex].Clone();
                newPole.position += Vector3.right * currentConfig.poleSpacing; // 稍微偏移
                currentConfig.poles.Add(newPole);
                selectedPoleIndex = currentConfig.poles.Count - 1;
            }
        }

        /// <summary>
        /// 向杆子添加环
        /// </summary>
        private void AddRingToPole(PoleConfiguration pole)
        {
            if (pole.rings.Count < pole.poleCapacity)
            {
                pole.rings.Add(new RingConfig(ColourEnum.Red));
            }
            else
            {
                EditorUtility.DisplayDialog("容量已满", $"此杆子已达到最大容量 ({pole.poleCapacity})", "确定");
            }
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        private void SaveConfig()
        {
            string path = EditorUtility.SaveFilePanelInProject("保存关卡配置", currentConfig.levelName, "asset", "保存配置");
            if (!string.IsNullOrEmpty(path))
            {
                AssetDatabase.CreateAsset(currentConfig, path);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"配置已保存到: {path}");
            }
        }

        /// <summary>
        /// 加载配置
        /// </summary>
        private void LoadConfig()
        {
            string path = EditorUtility.OpenFilePanel("加载关卡配置", "Assets", "asset");
            if (!string.IsNullOrEmpty(path))
            {
                string relativePath = path.Replace(Application.dataPath.Replace('/', '\\'), "Assets").Replace('\\', '/');
                currentConfig = AssetDatabase.LoadAssetAtPath<LevelConfig>(relativePath);
                if (currentConfig != null)
                {
                    newSceneName = currentConfig.levelName;
                    scenePath = currentConfig.scenePath;
                    selectedPoleIndex = -1;
                    Debug.Log($"配置已加载: {relativePath}");
                }
                else
                {
                    Debug.LogError($"无法加载配置: {relativePath}");
                }
            }
        }

        /// <summary>
        /// 验证配置
        /// </summary>
        private void ValidateConfig()
        {
            var result = LevelConfigValidator.Validate(currentConfig);
            result.DisplayDialog();
        }

        /// <summary>
        /// 生成关卡
        /// </summary>
        private void GenerateLevel()
        {
            // 验证配置
            var validationResult = LevelConfigValidator.Validate(currentConfig);
            if (!validationResult.isValid)
            {
                validationResult.DisplayDialog();
                return;
            }

            // 显示警告（如果有）
            if (validationResult.warnings.Count > 0)
            {
                string warningMsg = "配置有以下警告：\n\n";
                foreach (var warning in validationResult.warnings)
                {
                    warningMsg += "⚠ " + warning + "\n";
                }
                warningMsg += "\n是否继续生成？";

                if (!EditorUtility.DisplayDialog("配置警告", warningMsg, "继续", "取消"))
                {
                    return;
                }
            }

            // 确认生成
            string sceneFilePath = System.IO.Path.Combine(currentConfig.scenePath, currentConfig.levelName + ".unity").Replace("\\", "/");
            bool sceneExists = System.IO.File.Exists(sceneFilePath);

            string message = sceneExists
                ? $"场景文件已存在，将被覆盖:\n{sceneFilePath}\n\n确定要继续吗？"
                : $"将生成新场景:\n{sceneFilePath}\n\n确定要继续吗？";

            if (!EditorUtility.DisplayDialog("确认生成", message, "生成", "取消"))
            {
                return;
            }

            // 保存当前场景（如果已修改）
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            // 显示进度
            EditorUtility.DisplayProgressBar("生成关卡", "正在创建场景...", 0.3f);

            // 生成关卡
            bool success = LevelGenerator.GenerateLevel(currentConfig, out string errorMessage);

            EditorUtility.ClearProgressBar();

            if (success)
            {
                EditorUtility.DisplayDialog("生成成功",
                    $"关卡已成功生成!\n\n路径: {sceneFilePath}",
                    "确定");

                // 询问是否打开场景
                if (EditorUtility.DisplayDialog("打开场景", "是否立即打开新场景？", "打开", "稍后"))
                {
                    EditorSceneManager.OpenScene(sceneFilePath);
                }
            }
            else
            {
                EditorUtility.DisplayDialog("生成失败",
                    $"生成关卡时出错:\n{errorMessage}",
                    "确定");
            }
        }

        /// <summary>
        /// 打开场景
        /// </summary>
        private void OpenScene()
        {
            string sceneFilePath = System.IO.Path.Combine(scenePath, newSceneName + ".unity").Replace("\\", "/");

            if (!System.IO.File.Exists(sceneFilePath))
            {
                EditorUtility.DisplayDialog("场景不存在", $"场景文件不存在: {sceneFilePath}\n请先生成关卡", "确定");
                return;
            }

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(sceneFilePath);
            }
        }

        /// <summary>
        /// 绘制3D预览
        /// </summary>
        private void Draw3DPreview()
        {
            EditorGUILayout.LabelField("3D预览", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // 更新预览对象
            var pole = currentConfig.poles[selectedPoleIndex];
            previewRenderer.UpdatePreviewObject(pole, currentConfig);

            // 计算预览区域
            Rect previewRect = GUILayoutUtility.GetRect(200, 200);

            // 绘制预览
            previewRenderer.RenderPreview(previewRect);

            EditorGUILayout.EndVertical();

            // 预览控制按钮
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("重置视图"))
            {
                previewRenderer.ResetView();
            }
            GUILayout.FlexibleSpace();
            EditorGUILayout.LabelField("拖拽旋转 | 滚轮缩放", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();
        }

        #endregion
    }
}
