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
        // WX.CallJSFunction("wx", "shareAppMessageToGroup", new ShareAppMessageToGroupOption
        // {
        //     title = "实在过不去这关了，快来帮我",
        // });
        WX.shareAppMessageToGroup(new ShareAppMessageToGroupOption{
            title = "我太难了～～这关实在是过不去了，快来帮帮我",
            imageUrl = "https://example.com/image.png",
        });
    }
}

public class ShareAppMessageToGroupOption
{
    public string title;
    public string path;
    public string imageUrl;
}