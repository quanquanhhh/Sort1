// Author : xuejie.guo
using MythMerge.LauncherEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using MGame;
using MythMerge.Core;
using MythMerge.Save;
using UnityEngine;

namespace MythMerge
{
    public class GameApp : Singleton<GameApp>
    {
        private  Dictionary<Type, IModule> _modules ;
        private  Dictionary<Type, LogicSys> _systems ;

        // AOT reflects this method. Keep the argument order: settings, prepared package, lifetime token.
        public static async Task Entrance(object[] objects)
        {
            Log.Warning("--  Entrance  GameApp ----");
            Instance.OnInit();
            Instance.OnStart();
            Instance.StartGameLogic();
            
            Get<GameFsm>().StartState<FsmStateLoading>();
        }
        private void OnInit()
        {
            RegisterModuleAndSystem();
        }

        private void RegisterModuleAndSystem()
        {
            _modules = new Dictionary<Type, IModule>();
            _systems = new Dictionary<Type, LogicSys>();

            var types = Utility.Assembly.GetTypes();
            foreach (var type in types)
            {
                if (typeof(IModule).IsAssignableFrom(type))
                {
                    if (type.BaseType != null)
                    {
                        var property = type.BaseType.GetProperty("Instance");
                        if (property != null)
                        {
                            var module = (IModule)property.GetValue(null);
                            module.InitializeModule();
                            _modules.Add(type, module);
                        }
                    }
                }
                else if (typeof(LogicSys).IsAssignableFrom(type))
                { 
                    _systems.Add(type, (LogicSys)Activator.CreateInstance(type));
                    _systems[type].InitializeOnCreate();
                }
                
            }
        }


        private void OnStart()
        {
            //System's Start
            foreach (var logicSys in _systems)
            {
                logicSys.Value.OnStart();
            }
        }

        private void StartGameLogic()
        {
            //System's LogicStart
            foreach (var logicSys in _systems)
            {
                logicSys.Value.OnLogicStart();
            }
            
            foreach (var module in _modules)
            {
                module.Value.OnStartGameLogic();
            }
            
            AssetModule.Instance.UnloadUnusedAssets();
            
            
        }

        public static T Get<T>() where T : LogicSys
        {
            if (Instance._systems.ContainsKey(typeof(T)))
            {
                return (T)Instance._systems[typeof(T)];
            }

            return null;
        }

    }
}
