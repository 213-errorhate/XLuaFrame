using Framework.UI;
using Framework.Util;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Manager 
{
    public class UIManager : MonoBehaviour
    {
        public Transform canvasTrs;

        private Dictionary<string, Transform> m_UIGroups = new Dictionary<string, Transform>();

        private Transform m_UIParent;

        private void Awake()
        {
            m_UIParent = transform.parent.Find("UI");    
        }

        public void SetUIGroup(List<string> group)
        {
            for (int i = 0; i < group.Count; i++)
            {
                GameObject go = new GameObject("Group-"+group[i]);
                go.transform.SetParent(m_UIParent, false);
                m_UIGroups.Add(group[i], go.transform);
            }
        }

        public Transform GetUIGroup(string group)
        {
            if (!m_UIGroups.ContainsKey(group))
                Debug.LogError("group is not exist");
            return m_UIGroups[group];

        }

        public void OpenUI(string uiName, string group, string luaName)
        {
            GameObject ui = null;
            string uiPath = PathUtil.GetUIPath(uiName);
            Object uiObj = Manager.Pool.Spawn("UI",uiPath);
            Transform parent = GetUIGroup(group);
            if (uiObj != null) 
            {
                ui = uiObj as GameObject;
                ui.transform.SetParent(parent, false);
                UILogic uiLogic = ui.GetComponent<UILogic>();
                uiLogic.OnOpen();
                return;
            }

            Manager.Resource.LoadUIPrefab(uiName, (UnityEngine.Object obj) =>
            {
                ui = Instantiate(obj, canvasTrs) as GameObject;
                ui.transform.SetParent(parent, false);
                UILogic uiLogic = ui.GetComponent<UILogic>();
                uiLogic.AssetName = PathUtil.GetUIPath(uiName);
                uiLogic.Init(luaName);
                uiLogic.OnOpen();
            });
        }
    }

}