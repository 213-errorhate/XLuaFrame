using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class PoolObject
{
    //具体对象
    public Object Object;
    //对象名称
    public string Name;
    //上一次使用时间
    public DateTime LastUseTime;

    public PoolObject(string Name, Object Object)
    {
        this.Object = Object;
        this.Name = Name;
        LastUseTime = DateTime.Now;
    }
}
