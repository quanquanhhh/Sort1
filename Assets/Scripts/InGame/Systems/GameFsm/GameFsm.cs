using System;
using MythMerge;
using MythMerge.LauncherEngine;

namespace MGame
{
    public class GameFsm : LogicSys
    {
        public FsmStateBase lastState = null;
        public FsmStateBase currentState = null;

        public object[] stateEnterParams;
        
        private IFsmManager _fsmManager;
        private IFsm<GameFsm> _fsm;

        public Type[] fsmStateTypes =
        {
            typeof(FsmStateLoading),
            typeof(FsmStateMerge),
        };

        public override void InitializeOnCreate()
        {
            base.InitializeOnCreate();
            _fsmManager = new FsmManager();

            FsmState<GameFsm>[] fsmstates = new FsmState<GameFsm>[fsmStateTypes.Length];
            for (int i = 0; i < fsmStateTypes.Length; i++)
            {
                fsmstates[i] = (FsmState<GameFsm>) Activator.CreateInstance(fsmStateTypes[i]);
            }
            _fsm = _fsmManager.CreateFsm("GameFsm",this, fsmstates);
        }

        public void StartState<T>() where T : FsmStateBase, new()
        {
            if (_fsm == null)
            {
                Log.Error("You have to  initialize GameFsm before StartState");
                return;
            }
            _fsm.Start<T>();
        }

        public void ToState<T>(params object[] enterParams) where T : FsmStateBase, new()
        {
            if (_fsm == null) return;
            ((FsmStateBase)_fsm.CurrentState).ToState<T>(_fsm);

        }
    }
}