using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneLogic : LuaBehaviour
{
    public string SceneName;

    private Action m_luaActive;
    private Action m_luaInActive;
    private Action m_luaOnEnter;
    private Action m_luaOnQuit;

    public override void Init(string luaName)
    {
        base.Init(luaName);
        m_scriptEnv.Get("OnActive", out m_luaActive);
        m_scriptEnv.Get("OnInActive", out m_luaInActive);
        m_scriptEnv.Get("OnEnter", out m_luaOnEnter);
        m_scriptEnv.Get("OnQuit", out m_luaOnQuit);
    }

    public void OnActive()
    {
        m_luaActive?.Invoke();
    }

    public void OnInActive()
    {
        m_luaInActive?.Invoke();
    }

    public void OnEnter()
    {
        m_luaOnEnter?.Invoke();
    }

    public void OnQuit()
    {
        m_luaOnQuit?.Invoke();
    }

    protected override void Clear()
    {
        base.Clear();
        m_luaActive = null;
        m_luaInActive = null;
        m_luaOnEnter = null;
        m_luaOnQuit = null;
    }
}
