using Framework;
using Framework.Manager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStart : MonoBehaviour
{
    public GameMode GameMode;
    public bool OpenLog;
    void Start()
    {
        Manager.Event.Subscribe((int)GameEvent.StartLua, StartLua);
        Manager.Event.Subscribe((int)GameEvent.GameInit, GameInit);
        AppConst.GameMode = GameMode;
        AppConst.OpenLog = OpenLog;
        DontDestroyOnLoad(this);

        if (AppConst.GameMode == GameMode.UpdateMode)
            gameObject.AddComponent<HotUpdate>();
        else
            Manager.Event.Fire((int)GameEvent.GameInit);
    }

    private void GameInit(object args)
    {
        if (AppConst.GameMode != GameMode.EditorMode)
            Manager.Resource.ParseVersionPath();
        Manager.Lua.Init();
        //启动lua代码的两种方法
        //直接在lua代码中调用
        //在c#中使用Global.Get方法获取lua中的代码，使用Call调用lua中的代码
    }

    private void StartLua(object args)
    {
        Manager.Lua.StartLua("Main");
        XLua.LuaFunction fun = Manager.Lua.LuaEnv.Global.Get<XLua.LuaFunction>("main");
        fun.Call();

        Manager.Pool.CreateGameobjectPool("UI", 10);
        Manager.Pool.CreateGameobjectPool("Monster", 120);
        Manager.Pool.CreateGameobjectPool("Effect", 120);
        Manager.Pool.CreateGameobjectPool("AssetBundle", 300);
    }

    public void OnApplicationQuit()
    {
        Manager.Event.Unsubscribe((int)GameEvent.StartLua, StartLua);
        Manager.Event.Unsubscribe((int)GameEvent.GameInit, GameInit);
    }
}
