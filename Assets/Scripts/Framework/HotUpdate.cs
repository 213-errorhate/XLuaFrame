using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;
using UnityEngine;
using System.IO;
using Framework;
using Framework.Util;
using Framework.Manager;

public class HotUpdate : MonoBehaviour
{

    private byte[] m_ReadPathFileListData;
    private byte[] m_ServiceFileListData;
    public class DownFileInfo
    {
        public string url;
        public string fileName;
        public DownloadHandler fileData;
    }
    private int m_DownloadCount;

    /// <summary>
    /// 下载单个资源文件
    /// </summary>
    /// <param name="info"></param>
    /// <param name="Complete"></param>
    /// <returns></returns>
    IEnumerator DownLoadFile(DownFileInfo info, Action<DownFileInfo> Complete)
    {
        UnityWebRequest webRequest = UnityWebRequest.Get(info.url);
        yield return webRequest.SendWebRequest();
        if (webRequest.isHttpError || webRequest.isNetworkError)
        {
            //下载出错
            Debug.LogError(string.Format("DownFile Error  {0}", info.url));
            yield break;
        }
        yield return new WaitForSeconds(0.2f);

        info.fileData = webRequest.downloadHandler;
        Complete?.Invoke(info);
        webRequest.Dispose();
    }
/// <summary>
/// 下载多个资源文件
/// </summary>
/// <param name="infos"></param>
/// <param name="Complete"></param>
/// <param name="DownLoadALlComplete"></param>
/// <returns></returns>
    IEnumerator DownLoadFile(List<DownFileInfo> infos, Action<DownFileInfo> Complete, Action DownLoadALlComplete)
    {
        foreach (DownFileInfo info in infos)
        {
            yield return DownLoadFile(info,Complete);
        }
        DownLoadALlComplete?.Invoke();
    }

    private GameObject loadingobj;
    private LoadingUI loadingUI;
    private void Start()
    {
        GameObject go = Resources.Load<GameObject>("LoadingUI");
        loadingobj = Instantiate(go);
        loadingobj.transform.SetParent(Manager.UI.canvasTrs);
        loadingUI = loadingobj.GetComponent<LoadingUI>();

        if (IsFirstInstall())
        {
            ReleaseResources();
        }
        else
        {
            CheckUpdate();
        }
    }

    private bool IsFirstInstall()
    {
        //判断只读目录是否存在版本文件
        bool isExistsReadPath = FileUtil.IsExists(Path.Combine(PathUtil.ReadPath, AppConst.FileListName));
        //判断可读写目录是否存在版本文件
        bool isExistsReadWritePath = FileUtil.IsExists(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName));
        return isExistsReadPath && !isExistsReadWritePath;
    }

    private void ReleaseResources()
    {
        m_DownloadCount = 0;
        string url = PathUtil.GetStandardPath(Path.Combine(PathUtil.ReadPath, AppConst.FileListName));
        DownFileInfo info = new DownFileInfo();
        info.url = url;
        StartCoroutine(DownLoadFile(info, OnDownLoadReadPathFileListComplete));
    }

    private void OnDownLoadReadPathFileListComplete(DownFileInfo file)
    {
        m_ReadPathFileListData = file.fileData.data;
        List<DownFileInfo> fileInfos = FileUtil.GetFileList(file.fileData.text, PathUtil.ReadPath);
        StartCoroutine(DownLoadFile(fileInfos, OnReleaseFileComplete, OnReleaseAllFileComplete));
        loadingUI.InitProgress(fileInfos.Count, "正在释放资源，不消耗流量");
    }

    /// <summary>
    /// 释放文件资源
    /// </summary>
    /// <param name="fileInfo"></param>
    private void OnReleaseFileComplete(DownFileInfo fileInfo)
    {
        Debug.Log(string.Format("OnReleaseFileComplete: {0}", fileInfo.fileName));
        string writeFile = Path.Combine(PathUtil.ReadWritePath, fileInfo.fileName);
        FileUtil.WriteFile(writeFile, fileInfo.fileData.data);
        m_DownloadCount++;
        loadingUI.UpdateProgress(m_DownloadCount);
    }
    
    /// <summary>
    /// 将所有文件写入可读写目录
    /// </summary>
    private void OnReleaseAllFileComplete()
    {
        FileUtil.WriteFile(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName), m_ReadPathFileListData);
        CheckUpdate();
    }

    private void CheckUpdate()
    {
        string url = PathUtil.GetStandardPath(Path.Combine(AppConst.ResourcesUrl, AppConst.FileListName));
        DownFileInfo info = new DownFileInfo();
        info.url = url;
        StartCoroutine(DownLoadFile(info, OnDownLoadServiceFileListComplete));
    }

    /// <summary>
    /// 下载资源文件
    /// </summary>
    /// <param name="file"></param>
    private void OnDownLoadServiceFileListComplete(DownFileInfo file)
    {
        m_DownloadCount = 0;
        m_ServiceFileListData = file.fileData.data;
        List<DownFileInfo> fileInfos = FileUtil.GetFileList(file.fileData.text, AppConst.ResourcesUrl);
        List<DownFileInfo> downFileInfos = new List<DownFileInfo> ();
        for (int i = 0; i < fileInfos.Count; i++)
        {
            string localPath = Path.Combine(PathUtil.ReadWritePath, fileInfos[i].fileName);
            if (!Directory.Exists(localPath))
            {
                fileInfos[i].url = Path.Combine(AppConst.ResourcesUrl, fileInfos[i].fileName);
                downFileInfos.Add(fileInfos[i]);
            }
        }
        if (downFileInfos.Count > 0)
        {
            StartCoroutine(DownLoadFile(fileInfos, OnUpdateFileComplete, OnUpdateAllFileComplete));
            loadingUI.InitProgress(downFileInfos.Count, "正在更新");
        }
        else
            EnterGame();
    }

    /// <summary>
    /// 下载文件
    /// </summary>
    /// <param name="file"></param>
    private void OnUpdateFileComplete(DownFileInfo file)
    {
        Debug.Log(string.Format("OnUpdateFileComplete: {0}", file.fileName));
        string writeFile = Path.Combine(PathUtil.ReadWritePath, file.fileName);
        FileUtil.WriteFile(writeFile, file.fileData.data);
        m_DownloadCount++;
        loadingUI.UpdateProgress(m_DownloadCount);
    }

    private void OnUpdateAllFileComplete()
    {
        FileUtil.WriteFile(Path.Combine(PathUtil.ReadWritePath, AppConst.FileListName), m_ServiceFileListData);
        EnterGame();
        loadingUI.InitProgress(0, "正在载入...");
    }

    private void EnterGame()
    {
        Manager.Event.Fire((int)GameEvent.GameInit);
        Destroy(loadingobj);
    }
}
