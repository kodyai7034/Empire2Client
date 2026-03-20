using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Attach to any GameObject with an Animator to fully suppress root motion.
    ///
    /// Setting applyRootMotion=false prevents the Animator from moving the transform,
    /// but Unity's humanoid system still applies "body position" offsets to the visual mesh.
    /// This causes the mesh to drift forward during walk/run animations while the transform
    /// stays in place — the character appears to run away from their nameplate/collider.
    ///
    /// Implementing OnAnimatorMove() overrides Unity's root motion processing entirely.
    /// An empty implementation means: don't move anything, just play the animation in place.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class RootMotionDisabler : MonoBehaviour
    {
        private void OnAnimatorMove()
        {
            // Intentionally empty — prevents Unity from applying humanoid body position offsets.
            // All movement is handled by CharacterController on the parent GameObject.
        }
    }
}
