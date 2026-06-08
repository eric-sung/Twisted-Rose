using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

namespace LevelCreator
{
    /// <summary>
    /// 关卡场景生成器
    /// </summary>
    public class LevelGenerator
    {
        /// <summary>
        /// 生成关卡场景
        /// </summary>
        public static bool GenerateLevel(LevelConfig config, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // 1. 验证配置
                if (!config.IsValid())
                {
                    errorMessage = "配置验证失败";
                    return false;
                }

                // 2. 验证预制体引用
                if (!PrefabReferences.instance.ValidatePaths())
                {
                    errorMessage = "预制体路径验证失败，请检查配置";
                    return false;
                }

                // 3. 创建新场景
                Scene newScene = CreateSceneWithTemplate(config);

                string scenePath = System.IO.Path.Combine(config.scenePath, config.levelName + ".unity").Replace("\\", "/");

                // 确保目录存在
                string directory = System.IO.Path.GetDirectoryName(scenePath);
                if (!System.IO.Directory.Exists(directory))
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                // 4. 实例化管理器
                CreateManagers();

                // 5. 实例化UI
                CreateUI(config);

                // 6. 创建环境对象（地面等）
                CreateEnvironmentObjects(config);

                // 7. 实例化杆子和环
                List<GameObject> poles = CreatePolesAndRings(config);

                // 8. 配置LevelManager
                ConfigureLevelManager(poles);

                // 9. 配置GameManager
                ConfigureGameManager(config, poles);

                // 9. 处理阻塞杆子
                if (config.useBlockedPoles)
                {
                    SetupBlockedPoles(poles, config);
                }

                // 10. 保存场景
                EditorSceneManager.SaveScene(newScene, scenePath);
                AssetDatabase.Refresh();

                // 11. 添加到Build Settings
                if (config.autoAddToBuildSettings)
                {
                    AddSceneToBuildSettings(scenePath);
                }

                Debug.Log($"关卡生成成功: {scenePath}");
                return true;
            }
            catch (System.Exception e)
            {
                errorMessage = $"生成关卡时出错: {e.Message}";
                Debug.LogError(errorMessage);
                return false;
            }
        }

        /// <summary>
        /// 创建必需的管理器
        /// </summary>
        private static void CreateManagers()
        {
            // GameManager
            GameObject gameManager = new GameObject("GameManager");
            gameManager.AddComponent<GameManager>();

            // LevelManager
            GameObject levelManager = new GameObject("LevelManager");
            levelManager.AddComponent<LevelManager>();

            // TransferData
            GameObject transferData = new GameObject("TransferData");
            transferData.AddComponent<TransferData>();

            // SoundManager
            GameObject soundManager = new GameObject("SoundManager");
            soundManager.AddComponent<SoundManager>();

            Debug.Log("管理器已创建");
        }

        /// <summary>
        /// 创建UI
        /// </summary>
        private static void CreateUI(LevelConfig config)
        {
            GameObject canvasPrefab = PrefabReferences.instance.GetCanvasPrefab();
            if (canvasPrefab != null)
            {
                GameObject canvas = PrefabUtility.InstantiatePrefab(canvasPrefab) as GameObject;
                canvas.name = "Canvas";
                Debug.Log("UI已创建");
            }
            else
            {
                Debug.LogWarning("Canvas预制体未找到，跳过UI创建");
            }
        }

        /// <summary>
        /// 创建杆子和环
        /// </summary>
        private static List<GameObject> CreatePolesAndRings(LevelConfig config)
        {
            List<GameObject> poles = new List<GameObject>();
            GameObject containerPrefab = PrefabReferences.instance.GetContainerPrefab();

            if (containerPrefab == null)
            {
                Debug.LogError("Container预制体未找到");
                return poles;
            }

            for (int i = 0; i < config.poles.Count; i++)
            {
                PoleConfiguration poleConfig = config.poles[i];

                // 实例化杆子
                GameObject pole = PrefabUtility.InstantiatePrefab(containerPrefab) as GameObject;
                pole.name = $"Pole {i}";
                pole.transform.position = poleConfig.position;

                // 获取PoleScript组件
                PoleScript poleScript = pole.GetComponent<PoleScript>();
                if (poleScript != null)
                {
                    // 配置杆子
                    poleScript.PoleCount = poleConfig.poleCapacity;
                    poleScript.Rings = new List<GameObject>();

                    // 设置阻塞状态
                    if (config.useBlockedPoles && poleConfig.isBlocked)
                    {
                        poleScript.Blocked = true;
                        poleScript.blocked_index = poleConfig.blockedIndex;
                    }

                    // 创建环
                    CreateRingsOnPole(pole, poleScript, poleConfig, config);

                    poles.Add(pole);
                }
                else
                {
                    Debug.LogError($"杆子预制体缺少PoleScript组件: {pole.name}");
                }
            }

            Debug.Log($"已创建 {poles.Count} 个杆子");
            return poles;
        }

        /// <summary>
        /// 在杆子上创建环
        /// </summary>
        private static void CreateRingsOnPole(GameObject pole, PoleScript poleScript, PoleConfiguration poleConfig, LevelConfig config)
        {
            // 获取杆子的ChildPolePos列表
            List<Transform> childPositions = new List<Transform>();

            // 查找现有的ChildPolePos
            for (int i = 0; i < pole.transform.childCount; i++)
            {
                Transform child = pole.transform.GetChild(i);
                if (child.name.StartsWith("Child_"))
                {
                    childPositions.Add(child);
                }
            }

            // 如果需要更多位置，创建新的
            while (childPositions.Count < poleConfig.poleCapacity)
            {
                GameObject childPos = new GameObject($"Child_{childPositions.Count + 1}");
                childPos.transform.SetParent(pole.transform);
                childPos.transform.localPosition = new Vector3(0, childPositions.Count * 0.2f, 0);
                childPositions.Add(childPos.transform);
            }

            poleScript.ChildPolePos = childPositions;

            // 创建环
            for (int i = 0; i < poleConfig.rings.Count; i++)
            {
                RingConfig ringConfig = poleConfig.rings[i];
                GameObject ringPrefab = PrefabReferences.instance.GetRingPrefab(ringConfig.color);

                if (ringPrefab != null)
                {
                    GameObject ring = PrefabUtility.InstantiatePrefab(ringPrefab) as GameObject;
                    ring.name = $"Ring {ringConfig.color}";

                    // 设置环的位置
                    Transform targetPosition = childPositions[i];
                    ring.transform.position = targetPosition.position;
                    ring.transform.SetParent(targetPosition);

                    // 配置Ring_Movement组件
                    Ring_Movement ringMovement = ring.GetComponent<Ring_Movement>();
                    if (ringMovement != null)
                    {
                        ringMovement.Colour = ringConfig.color;
                        ringMovement.ChildPolePosition = targetPosition;
                        ringMovement.SecondPole = pole;

                        // 处理隐藏环
                        if (config.useHiddenRings && ringConfig.isHidden)
                        {
                            ringMovement.BLACKRING = true;
                            Debug.Log("screw blacked");
                            // 激活问号标记
                            if (ringMovement.QuestainMark != null)
                            {
                                ringMovement.QuestainMark.SetActive(true);
                            }
                        }
                    }

                    poleScript.Rings.Add(ring);
                }
                else
                {
                    Debug.LogError($"无法加载环预制体: {ringConfig.color}");
                }
            }

            // 设置已填充位置数量
            poleScript.FilledPoleCount = poleConfig.rings.Count;
            poleScript.PoleCount = poleConfig.poleCapacity;
        }

        /// <summary>
        /// 配置LevelManager
        /// </summary>
        private static void ConfigureLevelManager(List<GameObject> poles)
        {
            LevelManager levelManager = GameObject.FindObjectOfType<LevelManager>();
            if (levelManager != null)
            {
                levelManager.Poles = poles;
                Debug.Log("LevelManager已配置");
            }
            else
            {
                Debug.LogError("找不到LevelManager");
            }
        }

        /// <summary>
        /// 配置GameManager
        /// </summary>
        private static void ConfigureGameManager(LevelConfig config, List<GameObject> poles)
        {
            GameManager gameManager = GameObject.FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.NumberOfChildInPole = 4;
                gameManager.NumberOfColor = config.GetColorCount();

                // 设置完成杆子列表
                gameManager.FinishedPoleList = poles;

                // 查找并设置WinningCanvas
                GameObject winningCanvas = GameObject.Find("WinningCanvas");
                if (winningCanvas != null)
                {
                    gameManager.WinningCanvas = winningCanvas;
                }

                Debug.Log("GameManager已配置");
            }
            else
            {
                Debug.LogError("找不到GameManager");
            }
        }

        /// <summary>
        /// 设置阻塞杆子
        /// </summary>
        private static void SetupBlockedPoles(List<GameObject> poles, LevelConfig config)
        {
            for (int i = 0; i < config.poles.Count; i++)
            {
                PoleConfiguration poleConfig = config.poles[i];

                if (poleConfig.isBlocked && poleConfig.connectedPoleIndex >= 0)
                {
                    GameObject pole = poles[i];
                    GameObject connectedPole = poles[poleConfig.connectedPoleIndex];

                    PoleScript poleScript = pole.GetComponent<PoleScript>();
                    PoleScript connectedPoleScript = connectedPole.GetComponent<PoleScript>();

                    if (poleScript != null && connectedPoleScript != null)
                    {
                        // 创建BlockScript组件
                        BlockScript blockScript = pole.GetComponent<BlockScript>();
                        if (blockScript == null)
                        {
                            blockScript = pole.AddComponent<BlockScript>();
                        }

                        blockScript.FirstPole = pole;
                        blockScript.SecondPole = connectedPole;
                        blockScript.index = poleConfig.blockedIndex;

                        poleScript.BlockConnectedPole = connectedPole;

                        Debug.Log($"阻塞设置完成: Pole {i} -> Pole {poleConfig.connectedPoleIndex}");
                    }
                }
            }
        }

        /// <summary>
        /// 创建场景（尝试使用模板，否则使用空场景）
        /// </summary>
        private static Scene CreateSceneWithTemplate(LevelConfig config)
        {
            // 尝试从现有场景复制设置
            string templatePath = "Assets/Scenes/Level 1.unity";

            if (System.IO.File.Exists(templatePath))
            {
                // 从模板场景打开
                Scene templateScene = EditorSceneManager.OpenScene(templatePath, OpenSceneMode.Single);

                // 清理杆子（保留其他对象）
                GameObject[] allObjects = templateScene.GetRootGameObjects();
                foreach (GameObject obj in allObjects)
                {
                    if (obj.name.StartsWith("Pole "))
                    {
                        GameObject.DestroyImmediate(obj);
                    }
                }

                Debug.Log("使用Level 1作为模板场景");
                return templateScene;
            }
            else
            {
                // 没有模板，使用空场景
                Debug.LogWarning("未找到模板场景，使用空场景");
                return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        /// <summary>
        /// 创建环境对象（地面等）
        /// </summary>
        private static void CreateEnvironmentObjects(LevelConfig config)
        {
            // 根据配置创建地面
            if (config.createGroundPlane && GameObject.Find("Plane") == null)
            {
                // 创建地面
                GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
                plane.name = "Plane";
                plane.transform.position = Vector3.zero;
                plane.transform.localScale = new Vector3(10f, 1f, 10f);

                // 设置地面材质
                Renderer planeRenderer = plane.GetComponent<Renderer>();
                if (planeRenderer != null)
                {
                    planeRenderer.material = new Material(Shader.Find("Standard"));
                    planeRenderer.material.color = new Color(0.5f, 0.5f, 0.5f);
                }

                Debug.Log("已创建地面");
            }
        }

        /// <summary>
        /// 添加场景到Build Settings
        /// </summary>
        private static void AddSceneToBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

            // 检查场景是否已存在
            bool exists = scenes.Any(s => s.path == scenePath);
            if (!exists)
            {
                scenes.Add(new EditorBuildSettingsScene(scenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
                Debug.Log($"场景已添加到Build Settings: {scenePath}");
            }
        }
    }
}
