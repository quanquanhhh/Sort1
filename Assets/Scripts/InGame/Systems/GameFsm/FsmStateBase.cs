using MythMerge.LauncherEngine;

namespace MGame
{
    public class FsmStateBase : FsmState<GameFsm>
    {
        protected object[] gameParams;
        protected override void OnInit(IFsm<GameFsm> fsm)
        {
            base.OnInit(fsm);
        }

        protected override void OnEnter(IFsm<GameFsm> fsm)
        {
            gameParams = fsm.Owner.stateEnterParams;
            fsm.Owner.stateEnterParams = null;

            fsm.Owner.lastState = fsm.Owner.currentState;
            fsm.Owner.currentState = this;
            
            base.OnEnter(fsm);
        }
        public void ToState<T>(IFsm<GameFsm> procedureOwner) where T: FsmStateBase
        {
            ChangeState<T>(procedureOwner);
        }
    }
}