using UnityEngine;

namespace Assets.EntitySystem {

    /// <summary>
    /// Calculates velocity from how far a position moved between samples, so it works no matter what moves the object.
    /// </summary>
    public class VelocityTracker {

        Vector3 lastPosition;

        public Vector3 Velocity { get; private set; }

        public VelocityTracker(Vector3 startPosition) {
            lastPosition = startPosition;
        }

        /// <param name="position">The current world-space position.</param>
        /// <param name="deltaTime">The time passed since the previous sample.</param>
        public void Sample(Vector3 position, float deltaTime) {
            if (deltaTime <= 0f) return; // no time passes while the game is paused

            Velocity = (position - lastPosition) / deltaTime;
            lastPosition = position;
        }
    }
}
