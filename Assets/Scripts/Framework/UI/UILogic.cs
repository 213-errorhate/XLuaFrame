using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

namespace Framework.UI 
{
    public class UILogic : LuaBehaviour
    {
        public string AssetName;

        private Action m_luaOnOpen;
        private Action m_luaOnClose;
        public override void Init(string LuaName)
        {
            base.Init(LuaName);
            m_scriptEnv.Get("OnOpen", out m_luaOnOpen);
            m_scriptEnv.Get("OnClose", out m_luaOnClose);
        }

        public void OnOpen()
        {
            m_luaOnOpen?.Invoke();
        }

        public void Close()
        {
            m_luaOnClose?.Invoke();
            Manager.Manager.Pool.UnSpawn("UI", AssetName, gameObject);
        }

        protected override void Clear()
        {
            base.Clear();
            m_luaOnOpen = null;
            m_luaOnClose = null;
        }
    }
}