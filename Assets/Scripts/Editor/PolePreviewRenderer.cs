using UnityEngine;
using UnityEditor;

namespace LevelCreator
{
    /// <summary>
    /// 杆子3D预览渲染器
    /// </summary>
    public class PolePreviewRenderer
    {
        private PreviewRenderUtility previewUtility;
        private GameObject previewObject;
        private Vector2 previewDir = new Vector2(120f, -20f);
        private float previewZoom = 2f;

        public bool IsInitialized => previewUtility != null;

        /// <summary>
        /// 初始化预览
        /// </summary>
        public void Initialize()
        {
            if (previewUtility == null)
            {
                previewUtility = new PreviewRenderUtility();
                previewUtility.camera.fieldOfView = 30f;
                previewUtility.camera.nearClipPlane = 0.1f;
                previewUtility.camera.farClipPlane = 100f;
                previewUtility.camera.transform.position = new Vector3(0, 1, -3);
                previewUtility.camera.transform.LookAt(Vector3.zero);
            }
        }

        /// <summary>
        /// 更新预览对象
        /// </summary>
        public void UpdatePreviewObject(PoleConfiguration poleConfig, LevelConfig config)
        {
            ClearPreviewObject();

            if (poleConfig == null) return;

            // 创建简单的预览对象（使用基本几何体）
            previewObject = new GameObject("PreviewPole");

            // 创建杆子主体（圆柱体）
            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(previewObject.transform);
            pole.transform.localPosition = Vector3.zero;
            pole.transform.localScale = new Vector3(0.2f, poleConfig.poleCapacity * 0.3f, 0.2f);
            pole.GetComponent<Renderer>().sharedMaterial = GetPreviewMaterial(Color.gray);

            // 创建环
            for (int i = 0; i < poleConfig.rings.Count; i++)
            {
                var ringConfig = poleConfig.rings[i];
                GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = $"Ring {i}";
                ring.transform.SetParent(previewObject.transform);

                // 计算环的位置（从底部堆叠）
                float yOffset = (i * 0.3f) - (poleConfig.poleCapacity * 0.15f) + 0.15f;
                ring.transform.localPosition = new Vector3(0, yOffset, 0);
                ring.transform.localScale = Vector3.one * 0.3f;

                // 设置环的颜色
                Color ringColor = GetColorFromEnum(ringConfig.color);
                if (ringConfig.isHidden && config.useHiddenRings)
                {
                    ringColor = Color.black; // 隐藏环显示为黑色
                }
                ring.GetComponent<Renderer>().sharedMaterial = GetPreviewMaterial(ringColor);
            }

            // 创建底座
            GameObject baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.name = "Base";
            baseObj.transform.SetParent(previewObject.transform);
            baseObj.transform.localPosition = new Vector3(0, -(poleConfig.poleCapacity * 0.15f) - 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
            baseObj.GetComponent<Renderer>().sharedMaterial = GetPreviewMaterial(new Color(0.4f, 0.3f, 0.2f));
        }

        /// <summary>
        /// 获取颜色枚举对应的Unity颜色
        /// </summary>
        private Color GetColorFromEnum(ColourEnum colorEnum)
        {
            switch (colorEnum)
            {
                case ColourEnum.Red: return Color.red;
                case ColourEnum.Green: return Color.green;
                case ColourEnum.Blue: return Color.blue;
                case ColourEnum.Yellow: return Color.yellow;
                case ColourEnum.Pink: return new Color(1f, 0.4f, 0.7f);
                case ColourEnum.Violet:
                case ColourEnum.Purple: return new Color(0.5f, 0f, 1f);
                case ColourEnum.SkyBlue: return new Color(0.5f, 0.8f, 1f);
                case ColourEnum.Gold: return new Color(1f, 0.8f, 0f);
                case ColourEnum.DarkGreen: return new Color(0f, 0.4f, 0f);
                case ColourEnum.Silver: return new Color(0.75f, 0.75f, 0.75f);
                default: return Color.white;
            }
        }

        /// <summary>
        /// 获取预览材质
        /// </summary>
        private Material GetPreviewMaterial(Color color)
        {
            // 创建简单的Lambert材质
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }

        /// <summary>
        /// 渲染预览
        /// </summary>
        public void RenderPreview(Rect rect)
        {
            if (previewUtility == null || previewObject == null)
            {
                EditorGUI.DrawRect(rect, new Color(0.2f, 0.2f, 0.2f));
                EditorGUI.LabelField(rect, "预览不可用", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            // 处理输入
            HandleInput(rect);

            // 设置相机位置
            previewUtility.camera.transform.position = previewDir.x * previewZoom * Vector3.right +
                                                        previewDir.y * previewZoom * Vector3.up +
                                                        -3f * Vector3.forward;
            previewUtility.camera.transform.LookAt(Vector3.zero);

            // 渲染
            previewUtility.BeginPreview(rect, "background");
            previewUtility.camera.Render();
            previewUtility.EndPreview();
        }

        /// <summary>
        /// 处理输入
        /// </summary>
        private void HandleInput(Rect rect)
        {
            int controlID = GUIUtility.GetControlID("PreviewRotator".GetHashCode(), FocusType.Passive);
            Event e = Event.current;

            switch (e.GetTypeForControl(controlID))
            {
                case EventType.MouseDown:
                    if (rect.Contains(e.mousePosition))
                    {
                        GUIUtility.hotControl = controlID;
                        e.Use();
                    }
                    break;

                case EventType.MouseUp:
                    if (GUIUtility.hotControl == controlID)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;

                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == controlID)
                    {
                        previewDir += new Vector2(e.delta.x, e.delta.y) * 0.5f;
                        e.Use();
                    }
                    break;

                case EventType.ScrollWheel:
                    if (rect.Contains(e.mousePosition))
                    {
                        previewZoom += e.delta.y * 0.01f;
                        previewZoom = Mathf.Clamp(previewZoom, 0.5f, 5f);
                        e.Use();
                    }
                    break;
            }
        }

        /// <summary>
        /// 清除预览对象
        /// </summary>
        private void ClearPreviewObject()
        {
            if (previewObject != null)
            {
                GameObject.DestroyImmediate(previewObject);
                previewObject = null;
            }
        }

        /// <summary>
        /// 重置视图
        /// </summary>
        public void ResetView()
        {
            previewDir = new Vector2(120f, -20f);
            previewZoom = 2f;
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        public void Cleanup()
        {
            ClearPreviewObject();
            if (previewUtility != null)
            {
                previewUtility.Cleanup();
                previewUtility = null;
            }
        }
    }
}
