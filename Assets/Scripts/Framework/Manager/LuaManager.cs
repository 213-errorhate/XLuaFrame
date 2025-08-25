using Framework;
using Framework.Util;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XLua;

namespace Framework.Manager 
{
    public class LuaManager : MonoBehaviour
    {
        public LuaEnv LuaEnv;

        //所有lua文件名
        public List<string> LuaNames = new List<string>();

        public Dictionary<string, byte[]> m_LuaScripts = new Dictionary<string, byte[]>();

        public void Init()
        {
            LuaEnv = new LuaEnv();
            LuaEnv.AddBuildin("rapidjson", XLua.LuaDLL.Lua.LoadRapidJson);
            LuaEnv.AddLoader(Loader);
#if UNITY_EDITOR
            if (AppConst.GameMode == GameMode.EditorMode)
                EditorLoadLuaScript();
            else
#endif
                LoadLuaScript();

        }

        public void StartLua(string name)
        {
            LuaEnv.DoString(string.Format("require '{0}'", name));
        }

        private byte[] Loader(ref string name)
        {
            return GetLuaScript(name);
        }

        public byte[] GetLuaScript(string name)
        {
            name = name.Replace(".", "/");
            string fileName = PathUtil.GetLuaPath(name);
            byte[] luaScript = null;
            if (!m_LuaScripts.TryGetValue(fileName, out luaScript))
                Debug.LogError("lua script is not exist : " + fileName);
            return luaScript;
        }

        /// <summary>
        /// 非编辑器下编辑文件
        /// </summary>
        private void LoadLuaScript()
        {
            foreach (string name in LuaNames)
            {
                Manager.Resource.LoadLua(name, (UnityEngine.Object obj) =>
                {
                    AddLuaScript(name, (obj as TextAsset).bytes);
                    if (m_LuaScripts.Count >= LuaNames.Count)
                    {
                        //所有lua文件加载完成
                        Manager.Event.Fire((int)GameEvent.StartLua);
                        LuaNames.Clear();
                        LuaNames = null;
                    }
                });
            }
        }


#if UNITY_EDITOR
        /// <summary>
        /// 编辑器下加载所有Lua文件
        /// </summary>
        private void EditorLoadLuaScript()
        {
            string[] luaScripts = Directory.GetFiles(PathUtil.LuaPath, "*.bytes", SearchOption.AllDirectories);
            for (int i = 0; i < luaScripts.Length; i++)
            {
                string fileName = PathUtil.GetStandardPath(luaScripts[i]);
                byte[] file = File.ReadAllBytes(luaScripts[i]);
                AddLuaScript(PathUtil.GetUnityPath(fileName), file);
            }
            Manager.Event.Fire((int)GameEvent.StartLua);
        }
#endif

        public void AddLuaScript(string assetName, byte[] luaScript)
        {
            m_LuaScripts[assetName] = luaScript;
        }

        private void Update()
        {
            if (LuaEnv != null)
            {
                //清理Lua内存
                LuaEnv.Tick();
            }
        }

        private void OnDestroy()
        {
            if (LuaEnv != null)
            {
                LuaEnv.Dispose();
                LuaEnv = null;
            }
        }
    }

}