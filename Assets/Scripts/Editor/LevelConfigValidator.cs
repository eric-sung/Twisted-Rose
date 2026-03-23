using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace LevelCreator
{
    /// <summary>
    /// 关卡配置验证器
    /// </summary>
    public class LevelConfigValidator
    {
        /// <summary>
        /// 验证结果
        /// </summary>
        public class ValidationResult
        {
            public bool isValid;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();

            public ValidationResult()
            {
                isValid = true;
            }

            public void AddError(string error)
            {
                errors.Add(error);
                isValid = false;
            }

            public void AddWarning(string warning)
            {
                warnings.Add(warning);
            }

            public void DisplayDialog()
            {
                if (isValid && warnings.Count == 0)
                {
                    EditorUtility.DisplayDialog("验证成功", "配置完全有效，可以生成关卡！", "确定");
                }
                else if (isValid)
                {
                    string message = "配置有效，但有以下警告：\n\n";
                    foreach (var warning in warnings)
                    {
                        message += "⚠ " + warning + "\n";
                    }
                    EditorUtility.DisplayDialog("验证通过（有警告）", message, "确定");
                }
                else
                {
                    string message = "配置存在以下错误：\n\n";
                    foreach (var error in errors)
                    {
                        message += "❌ " + error + "\n";
                    }
                    if (warnings.Count > 0)
                    {
                        message += "\n警告：\n";
                        foreach (var warning in warnings)
                        {
                            message += "⚠ " + warning + "\n";
                        }
                    }
                    EditorUtility.DisplayDialog("验证失败", message, "确定");
                }
            }
        }

        /// <summary>
        /// 验证配置
        /// </summary>
        public static ValidationResult Validate(LevelConfig config)
        {
            ValidationResult result = new ValidationResult();

            // 1. 基本配置验证
            if (config == null)
            {
                result.AddError("配置为空");
                return result;
            }

            if (string.IsNullOrEmpty(config.levelName))
            {
                result.AddError("关卡名称未设置");
            }

            if (string.IsNullOrEmpty(config.scenePath))
            {
                result.AddError("场景路径未设置");
            }

            // 2. 杆子数量验证
            if (config.poles.Count == 0)
            {
                result.AddError("没有配置任何杆子");
            }

            if (config.poles.Count < 3)
            {
                result.AddWarning("杆子数量少于3个，游戏可能过于简单");
            }

            // 3. 杆子配置验证
            for (int i = 0; i < config.poles.Count; i++)
            {
                ValidatePole(config, config.poles[i], i, result);
            }

            // 4. 整体配置验证
            ValidateOverallConfig(config, result);

            // 5. 预制体验证
            ValidatePrefabs(result);

            return result;
        }

        /// <summary>
        /// 验证杆子配置
        /// </summary>
        private static void ValidatePole(LevelConfig config, PoleConfiguration pole, int index, ValidationResult result)
        {
            // 容量验证
            if (pole.poleCapacity <= 0)
            {
                result.AddError($"杆子 {index}: 容量必须大于0");
            }

            if (pole.poleCapacity > 8)
            {
                result.AddWarning($"杆子 {index}: 容量超过8个，可能影响游戏体验");
            }

            // 环数量验证
            if (pole.rings.Count > pole.poleCapacity)
            {
                result.AddError($"杆子 {index}: 环数量({pole.rings.Count})超过容量({pole.poleCapacity})");
            }

            // 颜色验证
            foreach (var ring in pole.rings)
            {
                if (ring.color == ColourEnum.black)
                {
                    result.AddWarning($"杆子 {index}: 包含黑色环（通常用于隐藏）");
                }
            }

            // 阻塞验证
            if (config.useBlockedPoles)
            {
                if (pole.isBlocked)
                {
                    if (pole.blockedIndex < 0 || pole.blockedIndex >= pole.poleCapacity)
                    {
                        result.AddError($"杆子 {index}: 阻塞索引({pole.blockedIndex})超出范围[0, {pole.poleCapacity - 1}]");
                    }

                    if (pole.connectedPoleIndex < 0 || pole.connectedPoleIndex >= config.poles.Count)
                    {
                        result.AddError($"杆子 {index}: 连接的杆子索引({pole.connectedPoleIndex})超出范围");
                    }

                    if (pole.connectedPoleIndex == index)
                    {
                        result.AddError($"杆子 {index}: 不能连接到自己");
                    }
                }
            }
        }

        /// <summary>
        /// 验证整体配置
        /// </summary>
        private static void ValidateOverallConfig(LevelConfig config, ValidationResult result)
        {
            int totalRings = config.GetTotalRingCount();
            int colorCount = config.GetColorCount();
            int poleCount = config.poles.Count;

            // 环总数验证
            if (totalRings == 0)
            {
                result.AddError("没有配置任何环");
            }

            if (totalRings > poleCount * 4)
            {
                result.AddWarning("环的数量相对于杆子数量过多，游戏可能过于困难");
            }

            // 颜色验证
            if (colorCount == 0)
            {
                result.AddError("没有使用任何颜色");
            }

            // 可解性基本检查
            int totalCapacity = 0;
            foreach (var pole in config.poles)
            {
                totalCapacity += pole.poleCapacity;
            }

            if (totalRings > totalCapacity)
            {
                result.AddError("环的总数超过所有杆子的总容量");
            }

            // 检查是否有足够的空位
            int emptySlots = totalCapacity - totalRings;
            if (emptySlots < colorCount)
            {
                result.AddWarning("空位数量少于颜色数量，游戏可能无法完成");
            }

            // 检查每个颜色的环数量是否为偶数（理想情况）
            Dictionary<ColourEnum, int> colorCounts = new Dictionary<ColourEnum, int>();
            foreach (var pole in config.poles)
            {
                foreach (var ring in pole.rings)
                {
                    if (colorCounts.ContainsKey(ring.color))
                        colorCounts[ring.color]++;
                    else
                        colorCounts[ring.color] = 1;
                }
            }

            foreach (var pair in colorCounts)
            {
                if (pair.Value % 2 != 0)
                {
                    result.AddWarning($"颜色 {pair.Key} 的环数量为奇数({pair.Value})，建议为偶数");
                }
            }
        }

        /// <summary>
        /// 验证预制体
        /// </summary>
        private static void ValidatePrefabs(ValidationResult result)
        {
            if (PrefabReferences.instance == null)
            {
                result.AddError("预制体配置资源未找到，请运行: Tools > Nut And Bolt > 初始化编辑器");
                return;
            }

            // 验证Container预制体
            if (!ValidatePrefabPath(PrefabReferences.instance.containerPrefabPath, "Container预制体", result))
            {
                return; // Container是必需的，如果缺失就停止
            }

            // 验证Canvas预制体
            ValidatePrefabPath(PrefabReferences.instance.canvasPrefabPath, "Canvas预制体", result);

            // 验证环预制体（至少验证基础颜色）
            ValidatePrefabPath(PrefabReferences.instance.ringRedPath, "红色环预制体", result);
            ValidatePrefabPath(PrefabReferences.instance.ringGreenPath, "绿色环预制体", result);
            ValidatePrefabPath(PrefabReferences.instance.ringBluePath, "蓝色环预制体", result);
        }

        /// <summary>
        /// 验证单个预制体路径
        /// </summary>
        private static bool ValidatePrefabPath(string path, string name, ValidationResult result)
        {
            if (string.IsNullOrEmpty(path))
            {
                result.AddError($"{name}路径未配置");
                return false;
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                result.AddError($"{name}未找到: {path}");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 快速验证（只检查关键错误）
        /// </summary>
        public static bool QuickValidate(LevelConfig config)
        {
            if (config == null || config.poles.Count == 0 || config.GetTotalRingCount() == 0)
            {
                return false;
            }

            if (PrefabReferences.instance == null)
            {
                return false;
            }

            return true;
        }
    }
}
