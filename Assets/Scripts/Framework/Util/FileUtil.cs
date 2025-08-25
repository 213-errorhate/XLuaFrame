using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static HotUpdate;

namespace Framework.Util
{
    public class FileUtil
    {

        /// <summary>
        /// 判断文件是否存在
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool IsExists(string path)
        {
            FileInfo file = new FileInfo(path);
            return file.Exists;
        }

        /// <summary>
        /// 写入文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="data"></param>
        public static void WriteFile(string path, byte[] data)
        {
            //获取标准路径
            path = PathUtil.GetStandardPath(path);
            //文件夹的路径
            string dir = path.Substring(0, path.LastIndexOf('/'));
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            FileInfo file = new FileInfo(path);
            if (file.Exists)
            {
                file.Delete();
            }
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(data, 0, data.Length);
                    fs.Close();
                }
            }
            catch
            {
                Debug.Log("WriteFile Error");
            }
        }

        /// <summary>
        /// 获取文件信息
        /// </summary>
        /// <param name="fileData"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static List<DownFileInfo> GetFileList(string fileData, string path)
        {
            //文件内容去除多余符号
            string content = fileData.Trim().Replace("\r", "");
            string[] files = content.Split('\n');
            List<DownFileInfo> downFileInfos = new List<DownFileInfo>(files.Length);
            for (int i = 0; i < files.Length; i++)
            {
                string[] info = files[i].Split("|");
                DownFileInfo fileInfo = new DownFileInfo();
                fileInfo.fileName = info[1];
                fileInfo.url = PathUtil.GetStandardPath(Path.Combine(path, info[1]));
                downFileInfos.Add(fileInfo);
            }
            return downFileInfos;
        }
    }
}
