using UnityEngine;
using UnityEditor;

namespace LevelCreator
{
    /// <summary>
    /// 快速开始 - 创建示例配置
    /// </summary>
    public class QuickStartConfig
    {
        [MenuItem("Tools/Nut And Bolt/快速开始 - 创建示例关卡")]
        public static void CreateExampleLevel()
        {
            // 创建一个简单的示例关卡配置
            LevelConfig config = ScriptableObject.CreateInstance<LevelConfig>();
            config.levelName = "Example Level";
            config.scenePath = "Assets/Scenes/";
            config.useHiddenRings = false;
            config.useBlockedPoles = false;
            config.autoAddToBuildSettings = false;

            // 添加3个杆子
            // Pole 0: 2个红色环
            PoleConfiguration pole0 = new PoleConfiguration();
            pole0.position = new Vector3(-2f, 0f, 0f);
            pole0.poleCapacity = 4;
            pole0.rings.Add(new RingConfig(ColourEnum.Red));
            pole0.rings.Add(new RingConfig(ColourEnum.Red));
            config.poles.Add(pole0);

            // Pole 1: 2个蓝色环
            PoleConfiguration pole1 = new PoleConfiguration();
            pole1.position = new Vector3(0f, 0f, 0f);
            pole1.poleCapacity = 4;
            pole1.rings.Add(new RingConfig(ColourEnum.Blue));
            pole1.rings.Add(new RingConfig(ColourEnum.Blue));
            config.poles.Add(pole1);

            // Pole 2: 1个红色 + 1个蓝色（混合）
            PoleConfiguration pole2 = new PoleConfiguration();
            pole2.position = new Vector3(2f, 0f, 0f);
            pole2.poleCapacity = 4;
            pole2.rings.Add(new RingConfig(ColourEnum.Red));
            pole2.rings.Add(new RingConfig(ColourEnum.Blue));
            config.poles.Add(pole2);

            // 保存配置
            string path = "Assets/ExampleLevelConfig.asset";
            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 选中并ping
            Selection.activeObject = config;
            EditorGUIUtility.PingObject(config);

            // 显示提示
            EditorUtility.DisplayDialog("示例关卡已创建",
                "已创建一个简单的示例关卡配置！\n\n" +
                "配置路径: Assets/ExampleLevelConfig.asset\n\n" +
                "下一步：\n" +
                "1. 打开关卡编辑器 (Tools > Nut And Bolt > 关卡编辑器)\n" +
                "2. 加载此配置\n" +
                "3. 生成关卡进行测试",
                "确定");

            Debug.Log($"示例关卡配置已创建: {path}");
        }

        [MenuItem("Tools/Nut And Bolt/快速开始 - 初始化并创建示例")]
        public static void InitializeAndCreateExample()
        {
            // 先初始化
            LevelCreatorSetup.InitializeLevelCreator();

            // 然后创建示例
            EditorUtility.DisplayDialog("下一步",
                "预制体配置已创建。\n\n" +
                "接下来请：\n" +
                "1. 配置预制体路径（在 Inspector 中）\n" +
                "2. 运行: Tools > Nut And Bolt > 快速开始 - 创建示例关卡",
                "确定");
        }
    }
}
