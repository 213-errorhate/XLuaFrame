using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Framework.Manager 
{
    public class Manager : MonoBehaviour
    {
        private static ResourceManager _resource;
        public static ResourceManager Resource
        {
            get { return _resource; }
        }

        private static LuaManager _lua;
        public static LuaManager Lua
        {
            get { return _lua; }
        }
        private static UIManager _ui;
        public static UIManager UI
        {
            get { return _ui; }
        }
        private static EntityManager _entity;
        public static EntityManager Entity
        {
            get { return _entity; }
        }
        private static MySceneManager _scene;
        public static MySceneManager Scene
        {
            get { return _scene; }
        }
        private static SoundManager _sound;
        public static SoundManager Sound
        {
            get { return _sound; }
        }
        private static EventManager _event;
        public static EventManager Event
        {
            get { return _event; }
        }
        private static PoolManager _pool;
        public static PoolManager Pool
        {
            get { return _pool; }
        }
        private static NetManager _net;
        public static NetManager Net
        {
            get { return _net; }
        }

        private void Awake()
        {
            _resource = GetComponent<ResourceManager>();
            _lua = GetComponent<LuaManager>();
            _ui = GetComponent<UIManager>();
            _entity = GetComponent<EntityManager>();
            _scene = GetComponent<MySceneManager>();
            _sound = GetComponent<SoundManager>();
            _event = GetComponent<EventManager>();
            _pool = GetComponent<PoolManager>();
            _net = GetComponent<NetManager>();
        }

    }


}