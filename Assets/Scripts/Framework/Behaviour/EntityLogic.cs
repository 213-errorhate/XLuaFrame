using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityLogic : LuaBehaviour
{
    private Action m_luaOnShow;
    private Action m_luaOnHide;

    public override void Init(string luaName)
    {
        base.Init(luaName);
        m_scriptEnv.Get("OnShow", out m_luaOnShow);
        m_scriptEnv.Get("OnHide", out m_luaOnHide);
    }

    public void OnShow()
    {
        m_luaOnShow?.Invoke();
    }

    public void OnHide()
    {
        m_luaOnHide?.Invoke();
    }

    protected override void Clear()
    {
        base.Clear();
        m_luaOnShow = null;
        m_luaOnHide = null;
    }
}
