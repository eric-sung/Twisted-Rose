using System.Collections.Generic;
using UnityEngine;

namespace LevelCreator
{
    /// <summary>
    /// 关卡配置数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Nut And Bolt/Level Configuration")]
    public class LevelConfig : ScriptableObject
    {
        [Header("基础设置")]
        [Tooltip("关卡名称，将作为场景文件名")]
        public string levelName = "Level 41";

        [Tooltip("场景保存路径")]
        public string scenePath = "Assets/Scenes/";

        [Header("杆子配置")]
        [Tooltip("所有杆子的配置列表")]
        public List<PoleConfiguration> poles = new List<PoleConfiguration>();

        [Header("特殊功能")]
        [Tooltip("是否启用隐藏环功能")]
        public bool useHiddenRings = false;

        [Tooltip("是否启用阻塞杆子功能")]
        public bool useBlockedPoles = false;

        [Tooltip("是否自动添加到Build Settings")]
        public bool autoAddToBuildSettings = true;

        [Header("自动布局设置")]
        [Tooltip("杆子之间的间距（用于自动布局）")]
        public float poleSpacing = 2f;

        [Tooltip("自动布局的起始位置")]
        public Vector3 layoutStartPosition = new Vector3(-4f, 0f, 0f);

        /// <summary>
        /// 验证配置是否完整有效
        /// </summary>
        public bool IsValid()
        {
            if (poles.Count == 0)
            {
                Debug.LogWarning("关卡没有配置任何杆子");
                return false;
            }

            if (string.IsNullOrEmpty(levelName))
            {
                Debug.LogWarning("关卡名称未设置");
                return false;
            }

            // 验证每个杆子配置
            for (int i = 0; i < poles.Count; i++)
            {
                if (!poles[i].IsValid())
                {
                    Debug.LogWarning($"杆子 {i} 配置无效");
                    return false;
                }

                // 验证连接的杆子索引
                if (poles[i].isBlocked && poles[i].connectedPoleIndex >= 0)
                {
                    if (poles[i].connectedPoleIndex >= poles.Count)
                    {
                        Debug.LogWarning($"杆子 {i} 连接的杆子索引 {poles[i].connectedPoleIndex} 超出范围");
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 获取关卡中环的总数
        /// </summary>
        public int GetTotalRingCount()
        {
            int count = 0;
            foreach (var pole in poles)
            {
                count += pole.GetRingCount();
            }
            return count;
        }

        /// <summary>
        /// 获取关卡中使用的颜色数量
        /// </summary>
        public int GetColorCount()
        {
            System.Collections.Generic.HashSet<ColourEnum> colors = new System.Collections.Generic.HashSet<ColourEnum>();
            foreach (var pole in poles)
            {
                foreach (var ring in pole.rings)
                {
                    colors.Add(ring.color);
                }
            }
            return colors.Count;
        }

        /// <summary>
        /// 克隆配置
        /// </summary>
        public LevelConfig Clone()
        {
            LevelConfig clone = ScriptableObject.CreateInstance<LevelConfig>();
            clone.levelName = levelName + " (Copy)";
            clone.scenePath = scenePath;
            clone.useHiddenRings = useHiddenRings;
            clone.useBlockedPoles = useBlockedPoles;
            clone.autoAddToBuildSettings = autoAddToBuildSettings;
            clone.poleSpacing = poleSpacing;
            clone.layoutStartPosition = layoutStartPosition;

            clone.poles.Clear();
            foreach (var pole in poles)
            {
                clone.poles.Add(pole.Clone());
            }

            return clone;
        }

        /// <summary>
        /// 应用自动布局（将杆子排列成一行）
        /// </summary>
        public void ApplyAutoLayout()
        {
            for (int i = 0; i < poles.Count; i++)
            {
                poles[i].position = layoutStartPosition + Vector3.right * (i * poleSpacing);
            }
        }

        /// <summary>
        /// 重置为默认配置
        /// </summary>
        public void ResetToDefault()
        {
            levelName = "New Level";
            scenePath = "Assets/Scenes/";
            poles.Clear();
            useHiddenRings = false;
            useBlockedPoles = false;
            autoAddToBuildSettings = true;
            poleSpacing = 2f;
            layoutStartPosition = new Vector3(-4f, 0f, 0f);
        }
    }
}
