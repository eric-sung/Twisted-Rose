using UnityEngine;

namespace LevelCreator
{
    /// <summary>
    /// 关卡难度评估器
    /// </summary>
    public class LevelDifficultyEvaluator
    {
        /// <summary>
        /// 难度等级
        /// </summary>
        public enum DifficultyLevel
        {
            VeryEasy,    // 非常简单
            Easy,        // 简单
            Medium,      // 中等
            Hard,        // 困难
            VeryHard,    // 非常困难
            Extreme      // 极限
        }

        /// <summary>
        /// 难度评估结果
        /// </summary>
        public class DifficultyResult
        {
            public DifficultyLevel level;
            public int starCount;
            public string description;
            public float difficultyScore; // 0-100

            public DifficultyResult(DifficultyLevel level, int stars, string desc, float score)
            {
                this.level = level;
                this.starCount = stars;
                this.description = desc;
                this.difficultyScore = score;
            }
        }

        /// <summary>
        /// 评估关卡难度
        /// </summary>
        public static DifficultyResult EvaluateDifficulty(LevelConfig config)
        {
            float score = 0f;

            // 1. 环的总数 (最多40分)
            int totalRings = config.GetTotalRingCount();
            score += Mathf.Min(totalRings * 1.5f, 40f);

            // 2. 颜色数量 (最多25分)
            int colorCount = config.GetColorCount();
            score += Mathf.Min(colorCount * 4f, 25f);

            // 3. 杆子数量 (最多15分)
            int poleCount = config.poles.Count;
            score += Mathf.Min(poleCount * 2f, 15f);

            // 4. 空间复杂度 (最多10分)
            float emptySpace = 0f;
            int totalCapacity = 0;
            foreach (var pole in config.poles)
            {
                totalCapacity += pole.poleCapacity;
                emptySpace += (pole.poleCapacity - pole.GetRingCount());
            }
            float emptyRatio = totalCapacity > 0 ? (float)emptySpace / totalCapacity : 0f;
            score += emptyRatio * 10f;

            // 5. 特殊功能加分
            if (config.useBlockedPoles)
            {
                int blockedPoleCount = 0;
                foreach (var pole in config.poles)
                {
                    if (pole.isBlocked) blockedPoleCount++;
                }
                score += blockedPoleCount * 2f;
            }

            if (config.useHiddenRings)
            {
                int hiddenRingCount = 0;
                foreach (var pole in config.poles)
                {
                    foreach (var ring in pole.rings)
                    {
                        if (ring.isHidden) hiddenRingCount++;
                    }
                }
                score += hiddenRingCount * 1f;
            }

            // 6. 颜色分布复杂度 (最多5分)
            float colorDistributionScore = EvaluateColorDistribution(config);
            score += colorDistributionScore;

            // 7. 估算最少移动步数 (最多20分)
            float moveScore = EstimateMinimumMoves(config);
            score += moveScore;

            // 标准化分数到0-100
            score = Mathf.Clamp(score, 0f, 100f);

            // 转换为难度等级
            DifficultyLevel level = GetDifficultyLevel(score);
            int stars = GetStarCount(score);
            string description = GetDifficultyDescription(level);

            return new DifficultyResult(level, stars, description, score);
        }

        /// <summary>
        /// 评估颜色分布复杂度
        /// </summary>
        private static float EvaluateColorDistribution(LevelConfig config)
        {
            // 计算每个颜色的环数量标准差
            System.Collections.Generic.Dictionary<ColourEnum, int> colorCounts = new System.Collections.Generic.Dictionary<ColourEnum, int>();

            foreach (var pole in config.poles)
            {
                foreach (var ring in pole.rings)
                {
                    if (colorCounts.ContainsKey(ring.color))
                    {
                        colorCounts[ring.color]++;
                    }
                    else
                    {
                        colorCounts[ring.color] = 1;
                    }
                }
            }

            if (colorCounts.Count == 0) return 0f;

            // 计算平均值
            int totalRings = config.GetTotalRingCount();
            float average = (float)totalRings / colorCounts.Count;

            // 计算方差
            float variance = 0f;
            foreach (var count in colorCounts.Values)
            {
                variance += Mathf.Pow(count - average, 2);
            }
            variance /= colorCounts.Count;

            // 标准差越大，分数越高（颜色分布越不均匀）
            return Mathf.Min(Mathf.Sqrt(variance) * 0.5f, 5f);
        }

        /// <summary>
        /// 估算最少移动步数
        /// </summary>
        private static float EstimateMinimumMoves(LevelConfig config)
        {
            int totalRings = config.GetTotalRingCount();
            int colorCount = config.GetColorCount();
            int poleCount = config.poles.Count;

            // 简化估算：每个颜色需要移动的次数
            // 这是一个启发式算法，不是精确解
            float movesPerColor = (float)totalRings / colorCount;
            float estimatedMoves = movesPerColor * colorCount * 1.5f;

            // 杆子越少，移动越复杂
            if (poleCount <= colorCount + 1)
            {
                estimatedMoves *= 1.3f;
            }
            else if (poleCount >= colorCount + 3)
            {
                estimatedMoves *= 0.8f;
            }

            return Mathf.Min(estimatedMoves, 20f);
        }

        /// <summary>
        /// 根据分数获取难度等级
        /// </summary>
        private static DifficultyLevel GetDifficultyLevel(float score)
        {
            if (score < 15f) return DifficultyLevel.VeryEasy;
            if (score < 30f) return DifficultyLevel.Easy;
            if (score < 50f) return DifficultyLevel.Medium;
            if (score < 70f) return DifficultyLevel.Hard;
            if (score < 85f) return DifficultyLevel.VeryHard;
            return DifficultyLevel.Extreme;
        }

        /// <summary>
        /// 根据分数获取星级
        /// </summary>
        private static int GetStarCount(float score)
        {
            if (score < 15f) return 1;
            if (score < 30f) return 2;
            if (score < 50f) return 3;
            if (score < 70f) return 4;
            if (score < 85f) return 5;
            return 6; // 极限难度用6星表示
        }

        /// <summary>
        /// 获取难度描述
        /// </summary>
        private static string GetDifficultyDescription(DifficultyLevel level)
        {
            switch (level)
            {
                case DifficultyLevel.VeryEasy:
                    return "非常简单 - 适合新手";
                case DifficultyLevel.Easy:
                    return "简单 - 热身关卡";
                case DifficultyLevel.Medium:
                    return "中等 - 需要思考";
                case DifficultyLevel.Hard:
                    return "困难 - 挑战性高";
                case DifficultyLevel.VeryHard:
                    return "非常困难 - 需要策略";
                case DifficultyLevel.Extreme:
                    return "极限 - 专家级挑战";
                default:
                    return "未知";
            }
        }

        /// <summary>
        /// 获取难度星级字符串
        /// </summary>
        public static string GetStarString(int starCount)
        {
            string stars = "";
            for (int i = 0; i < starCount && i < 6; i++)
            {
                stars += "★";
            }
            for (int i = starCount; i < 6; i++)
            {
                stars += "☆";
            }
            return stars;
        }
    }
}
