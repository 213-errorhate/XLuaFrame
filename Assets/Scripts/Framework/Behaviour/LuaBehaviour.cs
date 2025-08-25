using Framework.Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;
namespace Framework.Behaviour
{

}
public class LuaBehaviour : MonoBehaviour
{
    protected LuaEnv m_LuaEnv = Manager.Lua.LuaEnv;

    protected LuaTable m_scriptEnv;

    private Action m_luaInit;
    private Action m_luaUpdate;
    private Action m_luaDestroy;

    private void Awake()
    {
        m_scriptEnv = m_LuaEnv.NewTable();//为每个Lua脚本设置一个独立环境
        LuaTable meta = m_LuaEnv.NewTable();
        meta.Set("__index", m_LuaEnv.Global);
        m_scriptEnv.SetMetaTable(meta);
        meta.Dispose();

        m_scriptEnv.Set("self", this);
    }

    public virtual void Init(string LuaName)
    {
        m_LuaEnv.DoString(Manager.Lua.GetLuaScript(LuaName), LuaName, m_scriptEnv);
        m_scriptEnv.Get("Update", out m_luaUpdate);
        m_scriptEnv.Get("OnInit", out m_luaInit);
        m_luaInit?.Invoke();
    }


    private void Update()
    {
        m_luaUpdate?.Invoke();
    }

    protected virtual void Clear()
    {
        m_scriptEnv?.Dispose();

        m_luaUpdate = null;
        m_scriptEnv = null;
        m_luaInit = null;

    }

    private void OnDestroy()
    {
        m_luaDestroy?.Invoke();
        Clear();
    }

    private void OnApplicationQuit()
    {
        Clear();
    }
}

