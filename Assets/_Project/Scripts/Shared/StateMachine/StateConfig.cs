using Empire2.Shared.Data;

namespace Empire2.Shared.StateMachine
{
    /// <summary>
    /// Factory methods for pre-configured state machines.
    /// All transitions and action permissions are defined here as data.
    /// </summary>
    public static class StateConfig
    {
        /// <summary>
        /// Creates a player state machine with all transitions and action permissions
        /// from the data model specification.
        /// </summary>
        public static StateMachine<EntityState> CreatePlayerStateMachine()
        {
            var sm = new StateMachine<EntityState>(EntityState.Idle);

            // ── Transitions ─────────────────────────────────────

            // From Idle
            sm.AddTransition(EntityState.Idle, EntityState.Moving);
            sm.AddTransition(EntityState.Idle, EntityState.Combat);
            sm.AddTransition(EntityState.Idle, EntityState.Casting);
            sm.AddTransition(EntityState.Idle, EntityState.Sitting);
            sm.AddTransition(EntityState.Idle, EntityState.Stunned);
            sm.AddTransition(EntityState.Idle, EntityState.Dead);

            // From Moving
            sm.AddTransition(EntityState.Moving, EntityState.Idle);
            sm.AddTransition(EntityState.Moving, EntityState.Combat);
            sm.AddTransition(EntityState.Moving, EntityState.Stunned);
            sm.AddTransition(EntityState.Moving, EntityState.Dead);

            // From Combat
            sm.AddTransition(EntityState.Combat, EntityState.Idle);
            sm.AddTransition(EntityState.Combat, EntityState.Moving);
            sm.AddTransition(EntityState.Combat, EntityState.Casting);
            sm.AddTransition(EntityState.Combat, EntityState.Stunned);
            sm.AddTransition(EntityState.Combat, EntityState.Dead);

            // From Casting
            sm.AddTransition(EntityState.Casting, EntityState.Idle);
            sm.AddTransition(EntityState.Casting, EntityState.Stunned);
            sm.AddTransition(EntityState.Casting, EntityState.Dead);

            // From Sitting
            sm.AddTransition(EntityState.Sitting, EntityState.Idle);
            sm.AddTransition(EntityState.Sitting, EntityState.Combat);
            sm.AddTransition(EntityState.Sitting, EntityState.Stunned);
            sm.AddTransition(EntityState.Sitting, EntityState.Dead);

            // From Stunned
            sm.AddTransition(EntityState.Stunned, EntityState.Idle);
            sm.AddTransition(EntityState.Stunned, EntityState.Dead);

            // From Dead (respawn only)
            sm.AddTransition(EntityState.Dead, EntityState.Idle);

            // ── Action permissions ──────────────────────────────

            sm.SetActionPermissions(EntityState.Idle,
                EntityAction.Move, EntityAction.Attack, EntityAction.CastSpell,
                EntityAction.UseItem, EntityAction.Interact, EntityAction.Sit);

            sm.SetActionPermissions(EntityState.Moving,
                EntityAction.Attack, EntityAction.CastSpell, EntityAction.UseItem);

            sm.SetActionPermissions(EntityState.Combat,
                EntityAction.Move, EntityAction.Attack, EntityAction.CastSpell,
                EntityAction.UseItem);

            // Casting: no actions (must complete or be interrupted)
            sm.SetActionPermissions(EntityState.Casting);

            // Sitting: only Sit (to stand back up)
            sm.SetActionPermissions(EntityState.Sitting, EntityAction.Sit);

            // Stunned: no actions
            sm.SetActionPermissions(EntityState.Stunned);

            // Dead: no actions
            sm.SetActionPermissions(EntityState.Dead);

            return sm;
        }

        /// <summary>
        /// Creates an NPC state machine with behavioral state transitions.
        /// </summary>
        public static StateMachine<NpcState> CreateNpcStateMachine()
        {
            var sm = new StateMachine<NpcState>(NpcState.Idle);

            // From Idle
            sm.AddTransition(NpcState.Idle, NpcState.Patrol);
            sm.AddTransition(NpcState.Idle, NpcState.Chase);

            // From Patrol
            sm.AddTransition(NpcState.Patrol, NpcState.Idle);
            sm.AddTransition(NpcState.Patrol, NpcState.Chase);

            // From Chase
            sm.AddTransition(NpcState.Chase, NpcState.Attack);
            sm.AddTransition(NpcState.Chase, NpcState.Leash);
            sm.AddTransition(NpcState.Chase, NpcState.Dead);

            // From Attack
            sm.AddTransition(NpcState.Attack, NpcState.Chase);
            sm.AddTransition(NpcState.Attack, NpcState.Flee);
            sm.AddTransition(NpcState.Attack, NpcState.Dead);

            // From Flee
            sm.AddTransition(NpcState.Flee, NpcState.Dead);
            sm.AddTransition(NpcState.Flee, NpcState.Leash);

            // From Leash (return to spawn)
            sm.AddTransition(NpcState.Leash, NpcState.Idle);

            // From Dead (respawn)
            sm.AddTransition(NpcState.Dead, NpcState.Idle);

            return sm;
        }
    }
}
