using Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Util
{
    public class PathUtil
    {
        //根目录
        public static readonly string AseetPath = Application.dataPath;

        //需要打bundle的目录
        public static readonly string BundResourcesPath = AseetPath + "/BuildResources/";

        //bundle输出目录
        public static readonly string BundleOutPath = Application.streamingAssetsPath;

        //只读目录
        public static readonly string ReadPath = Application.streamingAssetsPath;

        //读写目录
        public static readonly string ReadWritePath = Application.persistentDataPath;

        //LuaScript目录
        public static readonly string LuaPath = BundResourcesPath + "LuaScripts";

        //bundle依赖文件路径
        public static string BundleResourcePath
        {
            get
            {
                if (AppConst.GameMode == GameMode.EditorMode)
                    return Application.streamingAssetsPath;
                return Application.persistentDataPath;
            }
        }

        /// <summary>
        /// 获取Unity的相对路径
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetUnityPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
            return path.Substring(path.IndexOf("Assets"));
        }

        public static string GetStandardPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
            return path.Trim().Replace("\\", "/");
        }

        public static string GetStandardLuaPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
            return path.Trim().Replace(".", "/");
        }

        public static string GetLuaPath(string value)
        {
            value = GetStandardLuaPath(value);
            return string.Format("Assets/BuildResources/LuaScripts/{0}.bytes", value);
        }
        public static string GetMusicPath(string value)
        {
            return string.Format("Assets/BuildResources/Audio/Music/{0}", value);
        }
        public static string GetSoundPath(string value)
        {
            return string.Format("Assets/BuildResources/Audio/Sound/{0}", value);
        }
        public static string GetModelPath(string value)
        {
            return string.Format("Assets/BuildResources/Model/Prefabs/{0}.prefab", value);
        }
        public static string GetUIPath(string value)
        {
            return string.Format("Assets/BuildResources/UI/Prefabs/{0}.prefab", value);
        }
        public static string GetEffectPath(string value)
        {
            return string.Format("Assets/BuildResources/Effect/Prefabs/{0}", value);
        }
        public static string GetSpritePath(string value)
        {
            return string.Format("Assets/BuildResources/Sprites/{0}", value);
        }
        public static string GetScenePath(string value)
        {
            return string.Format("Assets/BuildResources/Scenes/{0}.unity", value);
        }
    }

}