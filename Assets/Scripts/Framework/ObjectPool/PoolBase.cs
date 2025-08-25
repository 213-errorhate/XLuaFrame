using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class PoolBase : MonoBehaviour
{
    //自动释放时间/秒
    protected float m_ReleaseTiem;
    //上次释放资源的时间/毫微秒 1秒 = 10000000(毫微秒)
    protected long m_LastReleaseTime;
    //真正的对象池
    protected List<PoolObject> m_objects;

    public void Start()
    {
        m_LastReleaseTime = DateTime.Now.Ticks;
    }

    public void Init(float time)
    {
        m_ReleaseTiem = time;
        m_objects = new List<PoolObject>();
    }

    //取出对象
    public virtual Object Spawn(string name)
    {
        foreach (PoolObject po in m_objects)
        {
            if (po.Name == name)
            {
                m_objects.Remove(po);
                return po.Object;
            }
        }
        return null;
    }

    //回收对象
    public virtual void UnSpawn(string name, Object obj)
    {
        PoolObject po = new PoolObject(name, obj);
        m_objects.Add(po);
    }

    public virtual void Release()
    {

    }

    private void Update()
    {
        if (DateTime.Now.Ticks - m_LastReleaseTime > m_ReleaseTiem * 10000000)
        {
            m_LastReleaseTime = DateTime.Now.Ticks;
            Release();
        }
    }
}
