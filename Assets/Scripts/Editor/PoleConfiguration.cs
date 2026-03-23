using System;
using System.Collections.Generic;
using UnityEngine;

namespace LevelCreator
{
    /// <summary>
    /// 环的配置数据
    /// </summary>
    [Serializable]
    public class RingConfig
    {
        public ColourEnum color;
        public bool isHidden = false; // 是否隐藏（显示问号）

        public RingConfig()
        {
        }

        public RingConfig(ColourEnum color, bool isHidden = false)
        {
            this.color = color;
            this.isHidden = isHidden;
        }

        public RingConfig Clone()
        {
            return new RingConfig(color, isHidden);
        }
    }

    /// <summary>
    /// 杆子的配置数据
    /// </summary>
    [Serializable]
    public class PoleConfiguration
    {
        [Header("位置")]
        public Vector3 position = Vector3.zero;

        [Header("环配置")]
        public List<RingConfig> rings = new List<RingConfig>();

        [Header("杆子属性")]
        public int poleCapacity = 4; // 杆子容量（ChildPolePos数量）

        [Header("阻塞设置")]
        public bool isBlocked = false;
        public int blockedIndex = -1; // -1表示未阻塞
        public int connectedPoleIndex = -1; // 被连接的杆子索引

        public PoleConfiguration()
        {
            rings = new List<RingConfig>();
        }

        public PoleConfiguration Clone()
        {
            PoleConfiguration clone = new PoleConfiguration();
            clone.position = position;
            clone.poleCapacity = poleCapacity;
            clone.isBlocked = isBlocked;
            clone.blockedIndex = blockedIndex;
            clone.connectedPoleIndex = connectedPoleIndex;

            foreach (var ring in rings)
            {
                clone.rings.Add(ring.Clone());
            }

            return clone;
        }

        /// <summary>
        /// 获取环的总数量
        /// </summary>
        public int GetRingCount()
        {
            return rings.Count;
        }

        /// <summary>
        /// 验证配置是否有效
        /// </summary>
        public bool IsValid()
        {
            // 检查环数量不超过容量
            if (rings.Count > poleCapacity)
            {
                Debug.LogWarning($"杆子环数量({rings.Count})超过容量({poleCapacity})");
                return false;
            }

            // 检查阻塞索引有效
            if (isBlocked && (blockedIndex < 0 || blockedIndex >= poleCapacity))
            {
                Debug.LogWarning($"阻塞索引({blockedIndex})无效");
                return false;
            }

            return true;
        }
    }
}
