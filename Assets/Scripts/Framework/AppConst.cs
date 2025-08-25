using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework
{
    public enum GameMode
    {
        EditorMode,
        PackgeBundle,
        UpdateMode,
    }

    public enum GameEvent
    {
        GameInit = 10000,
        StartLua,
    }

    public class AppConst
    {
        public const string BundleExtension = ".ab";
        public const string FileListName = "filelist.txt";
        public static GameMode GameMode = GameMode.EditorMode;
        public static bool OpenLog = true;
        //热更新地址
        public const string ResourcesUrl = "http://192.168.61.1/AssetBundles";
    }
}