
using Kaco.Player;

namespace Kaco.Player
{
    public abstract class PlayerBaseState
    {
        protected PlayerMovement _ctx;//context

        public PlayerBaseState(PlayerMovement currentCtx)
        {
            _ctx = currentCtx;
        }

        public abstract void EnterState();
        public abstract void UpdateState();
        public abstract void ExitState();
    }

    public class PlayerIdleState : PlayerBaseState
    {
        public PlayerIdleState(PlayerMovement currentContext) : base(currentContext) { }

        public override void EnterState()
        {
            _ctx.CurrentGait = GaitState.Idle;
            _ctx.Speed2D = 0f;
            _ctx.IsWalking = false;
            _ctx.IsSprinting = false;
        }

        public override void UpdateState()
        {
            // 중력 적용
            _ctx.ApplyGravity();
            _ctx.FaceMoveDirection();
            // 이동 입력이 들어오면 MoveState로 전환
            if (_ctx.InputReader._moveComposite.sqrMagnitude > 0.01f)
            {
                _ctx.SwitchState(_ctx.MoveState);
            }

            // 땅에서 떨어지면 AirState(Fall)로 전환
            if (!_ctx.IsGrounded)
            {
                _ctx.SwitchState(_ctx.AirState);
            }
        }

        public override void ExitState() { }
    }


    public class PlayerMoveState : PlayerBaseState
    {
        public PlayerMoveState(PlayerMovement currentContext) : base(currentContext) { }

        public override void EnterState()
        {
            _ctx.IsWalking = true;
        }

        public override void UpdateState()
        {
            _ctx.ApplyGravity();
            _ctx.ReadInputAndCalculateDirection();
            _ctx.CalculateSpeedAndVelocity(); // 속도 계산 및 Gait 설정
            _ctx.FaceMoveDirection();
            _ctx.Move();

            // 입력이 없으면 Idle로 전환
            if (_ctx.InputReader._moveComposite.sqrMagnitude < 0.01f && _ctx.Speed2D < 0.1f)
            {
                _ctx.SwitchState(_ctx.IdleState);
            }

            // 땅에서 떨어지면 AirState로 전환
            if (!_ctx.IsGrounded)
            {
                _ctx.SwitchState(_ctx.AirState);
            }
        }

        public override void ExitState()
        {
            _ctx.IsWalking = false;
        }
    }

    public class PlayerAirState : PlayerBaseState
    {
        public PlayerAirState(PlayerMovement currentContext) : base(currentContext) { }

        public override void EnterState()
        {
            // 점프 상태 진입 시 필요한 처리 (예: 낙하 시작 시간 기록)
            _ctx.ResetFallingDuration();
        }

        public override void UpdateState()
        {
            _ctx.ApplyGravity();

            // 공중에서도 이동 제어가 가능하다면 아래 메서드 호출 (원하는 기획에 따라 제거 가능)
            _ctx.ReadInputAndCalculateDirection();
            _ctx.CalculateSpeedAndVelocity();
            _ctx.FaceMoveDirection();
            _ctx.Move();

            // 땅에 착지하면
            if (_ctx.IsGrounded && _ctx.Velocity.y <= 0.1f) // 상승 중이 아닐 때
            {
                // 입력이 있으면 Move, 없으면 Idle
                if (_ctx.InputReader._moveComposite.sqrMagnitude > 0.01f)
                    _ctx.SwitchState(_ctx.MoveState);
                else
                    _ctx.SwitchState(_ctx.IdleState);
            }
        }

        public override void ExitState() { }
    }


}
