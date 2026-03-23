using UnityEngine;
using System.Collections.Generic;

namespace LevelCreator
{
    /// <summary>
    /// 杆子自动布局工具
    /// </summary>
    public class PoleAutoLayoutTool
    {
        /// <summary>
        /// 自动生成并布局杆子
        /// </summary>
        /// <param name="config">关卡配置</param>
        /// <param name="poleCount">要生成的杆子数量</param>
        /// <param name="defaultCapacity">每个杆子的默认容量</param>
        public static void GenerateAndLayoutPoles(LevelConfig config, int poleCount, int defaultCapacity = 4)
        {
            if (poleCount <= 0)
            {
                Debug.LogWarning("杆子数量必须大于0");
                return;
            }

            // 清空现有杆子
            config.poles.Clear();

            // 创建指定数量的杆子
            for (int i = 0; i < poleCount; i++)
            {
                PoleConfiguration pole = new PoleConfiguration();
                pole.position = Vector3.zero; // 位置将由布局算法计算
                pole.poleCapacity = defaultCapacity;
                config.poles.Add(pole);
            }

            // 应用自动布局
            config.ApplyAutoLayout();

            Debug.Log($"已生成 {poleCount} 个杆子，使用 {config.layoutMode} 布局模式");
        }

        /// <summary>
        /// 快速生成对称布局（偶数个杆子）
        /// </summary>
        public static void GenerateSymmetricLayout(LevelConfig config, int poleCount, int defaultCapacity = 4)
        {
            if (poleCount <= 0)
            {
                Debug.LogWarning("杆子数量必须大于0");
                return;
            }

            config.poles.Clear();

            for (int i = 0; i < poleCount; i++)
            {
                PoleConfiguration pole = new PoleConfiguration();
                pole.poleCapacity = defaultCapacity;
                config.poles.Add(pole);
            }

            // 对称布局：从中心向两侧展开
            float totalWidth = (poleCount - 1) * config.poleSpacing;
            float startX = config.layoutStartPosition.x - totalWidth / 2f;

            for (int i = 0; i < poleCount; i++)
            {
                config.poles[i].position = new Vector3(
                    startX + i * config.poleSpacing,
                    config.layoutStartPosition.y,
                    config.layoutStartPosition.z
                );
            }

            Debug.Log($"已生成 {poleCount} 个杆子的对称布局");
        }

        /// <summary>
        /// 根据环数量和颜色数量自动生成杆子配置
        /// </summary>
        /// <param name="config">关卡配置</param>
        /// <param name="totalRings">环的总数</param>
        /// <param name="colorCount">颜色数量</param>
        /// <param name="extraEmptyPoles">额外空杆子数量</param>
        public static void GeneratePuzzleLayout(LevelConfig config, int totalRings, int colorCount, int extraEmptyPoles = 1)
        {
            if (totalRings <= 0 || colorCount <= 0)
            {
                Debug.LogWarning("环总数和颜色数必须大于0");
                return;
            }

            if (totalRings % colorCount != 0)
            {
                Debug.LogWarning($"环总数({totalRings})应该是颜色数({colorCount})的倍数");
            }

            // 计算每种颜色的环数量
            int ringsPerColor = totalRings / colorCount;

            // 计算最少需要的杆子数量（颜色数量 + 额外空杆子）
            int minPoles = colorCount + extraEmptyPoles;

            config.poles.Clear();

            // 生成杆子
            for (int i = 0; i < minPoles; i++)
            {
                PoleConfiguration pole = new PoleConfiguration();
                pole.poleCapacity = Mathf.Max(4, ringsPerColor + 1); // 容量至少为4或环数+1
                config.poles.Add(pole);
            }

            // 随机分配环到杆子上（避免完成状态）
            System.Random random = new System.Random();
            List<ColourEnum> allRings = new List<ColourEnum>();

            // 创建所有环
            ColourEnum[] colors = GetColors(colorCount);
            foreach (var color in colors)
            {
                for (int i = 0; i < ringsPerColor; i++)
                {
                    allRings.Add(color);
                }
            }

            // 打乱顺序
            for (int i = allRings.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                ColourEnum temp = allRings[i];
                allRings[i] = allRings[j];
                allRings[j] = temp;
            }

            // 分配环到杆子上
            int ringIndex = 0;
            for (int poleIdx = 0; poleIdx < config.poles.Count - extraEmptyPoles; poleIdx++)
            {
                int ringsForThisPole = random.Next(1, Mathf.Min(4, allRings.Count - ringIndex + 1));

                for (int i = 0; i < ringsForThisPole && ringIndex < allRings.Count; i++)
                {
                    config.poles[poleIdx].rings.Add(new RingConfig(allRings[ringIndex]));
                    ringIndex++;
                }
            }

            // 剩余的环放到倒数第二个杆子
            while (ringIndex < allRings.Count)
            {
                config.poles[Mathf.Max(0, config.poles.Count - extraEmptyPoles - 1)].rings.Add(
                    new RingConfig(allRings[ringIndex]));
                ringIndex++;
            }

            // 应用布局
            config.ApplyAutoLayout();

            Debug.Log($"已生成谜题布局: {totalRings}个环, {colorCount}种颜色, {minPoles}个杆子");
        }

        /// <summary>
        /// 获取指定数量的颜色枚举
        /// </summary>
        private static ColourEnum[] GetColors(int count)
        {
            ColourEnum[] allColors = new ColourEnum[]
            {
                ColourEnum.Red,
                ColourEnum.Green,
                ColourEnum.Blue,
                ColourEnum.Yellow,
                ColourEnum.Pink,
                ColourEnum.Purple,
                ColourEnum.SkyBlue,
                ColourEnum.Gold,
                ColourEnum.DarkGreen,
                ColourEnum.Silver
            };

            ColourEnum[] result = new ColourEnum[Mathf.Min(count, allColors.Length)];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = allColors[i];
            }

            return result;
        }

        /// <summary>
        /// 预览布局（返回杆子位置列表，不修改配置）
        /// </summary>
        public static Vector3[] PreviewLayout(LevelConfig config, int poleCount)
        {
            Vector3[] positions = new Vector3[poleCount];

            switch (config.layoutMode)
            {
                case LevelConfig.LayoutMode.SingleRow:
                    for (int i = 0; i < poleCount; i++)
                    {
                        positions[i] = config.layoutStartPosition + Vector3.right * (i * config.poleSpacing);
                    }
                    break;

                case LevelConfig.LayoutMode.Grid:
                    int columns = Mathf.Max(config.gridColumns, 1);
                    for (int i = 0; i < poleCount; i++)
                    {
                        int row = i / columns;
                        int col = i % columns;
                        positions[i] = config.layoutStartPosition + new Vector3(col * config.poleSpacing, 0, -row * config.rowSpacing);
                    }
                    break;

                case LevelConfig.LayoutMode.Circle:
                    if (poleCount > 0)
                    {
                        float angleStep = 360f / poleCount;
                        for (int i = 0; i < poleCount; i++)
                        {
                            float angle = i * angleStep * Mathf.Deg2Rad;
                            positions[i] = config.layoutStartPosition + new Vector3(
                                Mathf.Cos(angle) * config.circleRadius,
                                0,
                                Mathf.Sin(angle) * config.circleRadius
                            );
                        }
                    }
                    break;

                case LevelConfig.LayoutMode.Arc:
                    if (poleCount > 0)
                    {
                        float angleStep = 90f / Mathf.Max(poleCount - 1, 1);
                        Vector3 center = config.layoutStartPosition + Vector3.back * config.circleRadius;
                        for (int i = 0; i < poleCount; i++)
                        {
                            float angle = -45f + i * angleStep;
                            float rad = angle * Mathf.Deg2Rad;
                            positions[i] = center + new Vector3(
                                Mathf.Sin(rad) * config.circleRadius,
                                0,
                                Mathf.Cos(rad) * config.circleRadius - config.circleRadius
                            );
                        }
                    }
                    break;
            }

            return positions;
        }
    }
}
