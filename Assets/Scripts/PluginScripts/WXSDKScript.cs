using System;
using UnityEngine;
using GameAnalyticsSDK;
using System.Collections.Generic;
using WeChatWASM;


public class WXSDKScript : MonoBehaviour
{
    public static WXSDKScript Instance;

    public bool enableSdk;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(Instance);
        }
        else
        {
            DestroyImmediate(gameObject);
        }
    }

    private void Start()
    {
        if (enableSdk)
        {
            WX.InitSDK((int code)=> {
                // 你的主逻辑
            });
        }
    }

    public void ShareGrouop(string levelName)
    {
        WX.CallJSFunction("wx", "shareAppMessageToGroup", new ShareAppMessageToGroupOption
        {
            title = "群分享",
        });
    }
}

public class ShareAppMessageToGroupOption
{
    public string title;
    public string path;
    public string imageUrl;
}