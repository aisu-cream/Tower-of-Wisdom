using System;

namespace Assets.Scripts.Utils {
    public static class CSharpUtils {

        /// <summary>
        /// Checks if the given object is null. <br/>
        /// Destroyed or unassigned Unity objects also count as null.
        /// </summary>
        public static bool IsNull<T>(T obj) {
            // ?? and "is null" bypass Unity's overloaded ==, so Unity objects need their own check.
            return obj is null || (obj is UnityEngine.Object unityObj && unityObj == null);
        }

        /// <summary>
        /// Returns the given object if it is not null. Equivalent of Java's Objects.requireNonNull. <br/>
        /// Destroyed or unassigned Unity objects also count as null.
        /// </summary>
        /// <param name="obj">The object to check.</param>
        /// <param name="message">The message of the exception thrown when the object is null.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="obj"/> is null.</exception>
        public static T RequireNonNull<T>(T obj, string message) where T : class {
            if (IsNull(obj))
                throw new ArgumentNullException(null, message);

            return obj;
        }
    }
}
