using Framework.Manager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AssetPool : PoolBase
{
    public override Object Spawn(string name)
    {
        return Spawn(name);
    }

    public override void UnSpawn(string name, Object obj)
    {
        base.UnSpawn(name, obj);
    }

    public override void Release()
    {
        base.Release();
        foreach (PoolObject item in m_objects)
        {
            if (DateTime.Now.Ticks - item.LastUseTime.Ticks >= m_ReleaseTiem * 10000000)
            {
                Debug.Log("AssetPool release time:" + DateTime.Now + "unload ab :" + item.Name);
                Manager.Resource.UnLoadBundle(item.Object);
                m_objects.Remove(item);
                Release();
                return;
            }
        }
    }
}
