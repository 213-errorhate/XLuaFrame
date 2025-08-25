using Framework.Manager;
using Framework.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Manager 
{
    public class EntityManager : MonoBehaviour
    {
        private Dictionary<string, GameObject> m_Entitys = new Dictionary<string, GameObject>();
        private Dictionary<string, Transform> m_Groups = new Dictionary<string, Transform>();

        private Transform m_EntityParent;

        private void Awake()
        {
            m_EntityParent = transform.parent.Find("Entity");
        }

        public void SetEntityGroup(List<string> group)
        {
            for (int i = 0; i < group.Count; i++)
            {
                GameObject go = new GameObject("Group-" + group[i]);
                go.transform.SetParent(m_EntityParent, false);
                m_Groups.Add(group[i], go.transform);
            }
        }

        private Transform GetUIGroup(string group)
        {
            if (!m_Groups.ContainsKey(group))
                Debug.LogError("group is not exist");
            return m_Groups[group];

        }

        public void ShowEntity(string name, string group, string luaName)
        {
            GameObject entity = null;
            if (m_Entitys.TryGetValue(name, out entity))
            {
                EntityLogic logic = entity.GetComponent<EntityLogic>();
                logic.OnShow();
                return;
            }


            Manager.Resource.LoadPrefab(name, (UnityEngine.Object obj) =>
            {
                entity = Instantiate(obj) as GameObject;

                Transform parent = GetUIGroup(group);
                entity.transform.SetParent(parent, false);
                EntityLogic logic = entity.GetComponent<EntityLogic>();
                logic.Init(luaName);
                logic.OnShow();
            });
        }
    }

}