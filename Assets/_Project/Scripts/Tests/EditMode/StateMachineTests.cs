using NUnit.Framework;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.StateMachine;

namespace Empire2.Tests
{
    [TestFixture]
    public class StateMachineTests
    {
        // ── Core framework tests ────────────────────────────────

        [Test]
        public void InitialState_IsSetCorrectly()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            Assert.AreEqual(EntityState.Idle, sm.CurrentState);
        }

        [Test]
        public void LegalTransition_Succeeds()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);

            bool result = sm.TryTransition(EntityState.Moving);

            Assert.IsTrue(result);
            Assert.AreEqual(EntityState.Moving, sm.CurrentState);
        }

        [Test]
        public void IllegalTransition_Rejected()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            // No transition from Idle to Dead defined

            bool result = sm.TryTransition(EntityState.Dead);

            Assert.IsFalse(result);
            Assert.AreEqual(EntityState.Idle, sm.CurrentState);
        }

        [Test]
        public void TransitionToSameState_Ignored()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Idle);

            bool result = sm.TryTransition(EntityState.Idle);

            Assert.IsFalse(result);
            Assert.AreEqual(EntityState.Idle, sm.CurrentState);
        }

        [Test]
        public void CanPerformAction_AllowedInState_ReturnsTrue()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.SetActionPermissions(EntityState.Idle, EntityAction.Move, EntityAction.Attack);

            Assert.IsTrue(sm.CanPerformAction(EntityAction.Move));
            Assert.IsTrue(sm.CanPerformAction(EntityAction.Attack));
        }

        [Test]
        public void CanPerformAction_NotAllowedInState_ReturnsFalse()
        {
            var sm = new StateMachine<EntityState>(EntityState.Stunned);
            sm.SetActionPermissions(EntityState.Stunned); // No actions allowed

            Assert.IsFalse(sm.CanPerformAction(EntityAction.Move));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.Attack));
        }

        [Test]
        public void CanPerformAction_NoPermissionsDefined_ReturnsFalse()
        {
            var sm = new StateMachine<EntityState>(EntityState.Dead);
            // No permissions set for Dead state at all

            Assert.IsFalse(sm.CanPerformAction(EntityAction.Move));
        }

        [Test]
        public void ForceState_BypassesTransitionValidation()
        {
            var sm = new StateMachine<EntityState>(EntityState.Dead);
            // No transition from Dead to Idle defined

            sm.ForceState(EntityState.Idle);

            Assert.AreEqual(EntityState.Idle, sm.CurrentState);
        }

        [Test]
        public void OnEnter_FiresOnTransition()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);

            bool entered = false;
            sm.OnEnter(EntityState.Moving, () => entered = true);

            sm.TryTransition(EntityState.Moving);

            Assert.IsTrue(entered);
        }

        [Test]
        public void OnExit_FiresOnTransition()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);

            bool exited = false;
            sm.OnExit(EntityState.Idle, () => exited = true);

            sm.TryTransition(EntityState.Moving);

            Assert.IsTrue(exited);
        }

        [Test]
        public void OnEnter_FiresOnForceState()
        {
            var sm = new StateMachine<EntityState>(EntityState.Dead);

            bool entered = false;
            sm.OnEnter(EntityState.Idle, () => entered = true);

            sm.ForceState(EntityState.Idle);

            Assert.IsTrue(entered);
        }

        [Test]
        public void TransitionDuringCallback_Queued()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);
            sm.AddTransition(EntityState.Moving, EntityState.Combat);

            // When entering Moving, immediately try to transition to Combat
            sm.OnEnter(EntityState.Moving, () => sm.TryTransition(EntityState.Combat));

            sm.TryTransition(EntityState.Moving);

            // Should end up in Combat (queued transition processed after Moving enter)
            Assert.AreEqual(EntityState.Combat, sm.CurrentState);
        }

        [Test]
        public void OnEnter_ReceivesCorrectOldAndNewState()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);

            EntityState capturedOld = default, capturedNew = default;
            sm.OnEnter(EntityState.Moving, (old, cur) => { capturedOld = old; capturedNew = cur; });

            sm.TryTransition(EntityState.Moving);

            Assert.AreEqual(EntityState.Idle, capturedOld);
            Assert.AreEqual(EntityState.Moving, capturedNew);
        }

        [Test]
        public void ExceptionInCallback_DoesNotDeadlockStateMachine()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);
            sm.AddTransition(EntityState.Moving, EntityState.Combat);
            sm.OnCallbackError = _ => { }; // Suppress error output

            sm.OnEnter(EntityState.Moving, () => throw new System.Exception("test"));

            sm.TryTransition(EntityState.Moving);

            // State machine should not be stuck — next transition should work
            Assert.AreEqual(EntityState.Moving, sm.CurrentState);
            Assert.IsTrue(sm.TryTransition(EntityState.Combat));
            Assert.AreEqual(EntityState.Combat, sm.CurrentState);
        }

        [Test]
        public void ForceState_ReentrantSafe()
        {
            var sm = new StateMachine<EntityState>(EntityState.Dead);
            sm.AddTransition(EntityState.Idle, EntityState.Moving);

            // ForceState to Idle, callback tries to transition to Moving
            sm.OnEnter(EntityState.Idle, () => sm.TryTransition(EntityState.Moving));

            sm.ForceState(EntityState.Idle);

            // Queued transition should have been processed
            Assert.AreEqual(EntityState.Moving, sm.CurrentState);
        }

        [Test]
        public void NpcConfig_ChaseToDead_Legal()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Chase);
            Assert.IsTrue(sm.TryTransition(NpcState.Dead));
        }

        // ── Player state config tests ───────────────────────────

        [Test]
        public void PlayerConfig_IdleAllowsAllActions()
        {
            var sm = StateConfig.CreatePlayerStateMachine();

            Assert.IsTrue(sm.CanPerformAction(EntityAction.Move));
            Assert.IsTrue(sm.CanPerformAction(EntityAction.Attack));
            Assert.IsTrue(sm.CanPerformAction(EntityAction.CastSpell));
            Assert.IsTrue(sm.CanPerformAction(EntityAction.UseItem));
            Assert.IsTrue(sm.CanPerformAction(EntityAction.Interact));
        }

        [Test]
        public void PlayerConfig_StunnedAllowsNoActions()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Stunned);

            Assert.IsFalse(sm.CanPerformAction(EntityAction.Move));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.Attack));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.CastSpell));
        }

        [Test]
        public void PlayerConfig_DeadAllowsNoActions()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Dead);

            Assert.IsFalse(sm.CanPerformAction(EntityAction.Move));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.Attack));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.UseItem));
        }

        [Test]
        public void PlayerConfig_CastingAllowsNoActions()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Casting);

            Assert.IsFalse(sm.CanPerformAction(EntityAction.Move));
            Assert.IsFalse(sm.CanPerformAction(EntityAction.Attack));
        }

        [Test]
        public void PlayerConfig_IdleToMoving_Legal()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            Assert.IsTrue(sm.TryTransition(EntityState.Moving));
        }

        [Test]
        public void PlayerConfig_StunnedToMoving_Illegal()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Stunned);
            Assert.IsFalse(sm.TryTransition(EntityState.Moving));
        }

        [Test]
        public void PlayerConfig_DeadToCombat_Illegal()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Dead);
            Assert.IsFalse(sm.TryTransition(EntityState.Combat));
        }

        [Test]
        public void PlayerConfig_IdleToDead_Legal()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            Assert.IsTrue(sm.TryTransition(EntityState.Dead));
        }

        [Test]
        public void PlayerConfig_DeadToIdle_Legal_Respawn()
        {
            var sm = StateConfig.CreatePlayerStateMachine();
            sm.ForceState(EntityState.Dead);
            Assert.IsTrue(sm.TryTransition(EntityState.Idle));
        }

        // ── StateChangedEvent tests ─────────────────────────────

        [SetUp]
        public void SetUp() => EventBus.Clear();

        [TearDown]
        public void TearDown() => EventBus.Clear();

        [Test]
        public void StateChangedEvent_FieldsPreserved()
        {
            StateChangedEvent recv = default;
            EventBus.Subscribe<StateChangedEvent>(e => recv = e);

            EventBus.Publish(new StateChangedEvent(entityNetId: 5, oldState: (int)EntityState.Idle, newState: (int)EntityState.Moving));

            Assert.AreEqual(5u, recv.EntityNetId);
            Assert.AreEqual((int)EntityState.Idle, recv.OldState);
            Assert.AreEqual((int)EntityState.Moving, recv.NewState);
        }

        // ── NPC state config tests ──────────────────────────────

        [Test]
        public void NpcConfig_ChaseToLeash_Legal()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Chase);
            Assert.IsTrue(sm.TryTransition(NpcState.Leash));
        }

        [Test]
        public void NpcConfig_DeadToChase_Illegal()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Dead);
            Assert.IsFalse(sm.TryTransition(NpcState.Chase));
        }

        [Test]
        public void NpcConfig_AttackToFlee_Legal()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Attack);
            Assert.IsTrue(sm.TryTransition(NpcState.Flee));
        }

        [Test]
        public void NpcConfig_LeashToIdle_Legal()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Leash);
            Assert.IsTrue(sm.TryTransition(NpcState.Idle));
        }

        [Test]
        public void NpcConfig_DeadToIdle_Legal_Respawn()
        {
            var sm = StateConfig.CreateNpcStateMachine();
            sm.ForceState(NpcState.Dead);
            Assert.IsTrue(sm.TryTransition(NpcState.Idle));
        }
    }
}
