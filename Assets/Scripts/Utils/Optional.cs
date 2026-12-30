using System;
using System.Collections.Generic;

namespace Assets.Scripts.Utils {

    /// <summary>
    /// Creates <see cref="Optional{T}"/> instances. Equivalent of the static methods of Java's Optional.
    /// </summary>
    public static class Optional {

        /// <summary>Wraps a value that must not be null.</summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is null.</exception>
        public static Optional<T> Of<T>(T value) {
            if (CSharpUtils.IsNull(value))
                throw new ArgumentNullException(nameof(value));

            return new Optional<T>(value);
        }

        /// <summary>Wraps a value, or returns an empty Optional if the value is null.</summary>
        public static Optional<T> OfNullable<T>(T value) {
            return CSharpUtils.IsNull(value) ? default : new Optional<T>(value);
        }

        /// <summary>Returns an empty Optional.</summary>
        public static Optional<T> Empty<T>() => default;
    }

    /// <summary>
    /// A container that may or may not hold a value. Equivalent of Java's Optional. <br/>
    /// An Optional holding a Unity object becomes empty once that object is destroyed.
    /// </summary>
    public readonly struct Optional<T> : IEquatable<Optional<T>> {

        readonly T value;
        readonly bool hasValue;

        internal Optional(T value) {
            this.value = value;
            hasValue = true;
        }

        // Null is rechecked on every access because a Unity object can be destroyed after it is wrapped.
        public bool IsPresent => hasValue && !CSharpUtils.IsNull(value);
        public bool IsEmpty => !IsPresent;

        /// <summary>Returns the value.</summary>
        /// <exception cref="InvalidOperationException">Thrown when there is no value.</exception>
        public T Get() => OrElseThrow();

        /// <summary>Runs the action with the value, if there is one.</summary>
        public void IfPresent(Action<T> action) {
            if (IsPresent) action(value);
        }

        /// <summary>Runs the action with the value if there is one, otherwise runs the empty action.</summary>
        public void IfPresentOrElse(Action<T> action, Action emptyAction) {
            if (IsPresent) action(value);
            else emptyAction();
        }

        /// <summary>Keeps the value only if it matches the predicate.</summary>
        public Optional<T> Filter(Predicate<T> predicate) {
            return IsPresent && predicate(value) ? this : default;
        }

        /// <summary>Transforms the value. The result is empty if the mapper returns null.</summary>
        public Optional<R> Map<R>(Func<T, R> mapper) {
            return IsPresent ? Optional.OfNullable(mapper(value)) : default;
        }

        /// <summary>Transforms the value with a mapper that already returns an Optional.</summary>
        public Optional<R> FlatMap<R>(Func<T, Optional<R>> mapper) {
            return IsPresent ? mapper(value) : default;
        }

        /// <summary>Returns this Optional if it has a value, otherwise the supplied one.</summary>
        public Optional<T> Or(Func<Optional<T>> supplier) => IsPresent ? this : supplier();

        /// <summary>Returns the value, or the given fallback if there is none.</summary>
        public T OrElse(T other) => IsPresent ? value : other;

        /// <summary>Returns the value, or the result of the supplier if there is none.</summary>
        public T OrElseGet(Func<T> supplier) => IsPresent ? value : supplier();

        /// <summary>Returns the value.</summary>
        /// <exception cref="InvalidOperationException">Thrown when there is no value.</exception>
        public T OrElseThrow() {
            return IsPresent ? value : throw new InvalidOperationException("No value present");
        }

        /// <summary>Returns the value, or throws the supplied exception if there is none.</summary>
        public T OrElseThrow(Func<Exception> exceptionSupplier) {
            return IsPresent ? value : throw exceptionSupplier();
        }

        public bool Equals(Optional<T> other) {
            if (!IsPresent || !other.IsPresent)
                return IsPresent == other.IsPresent;

            return EqualityComparer<T>.Default.Equals(value, other.value);
        }

        public override bool Equals(object obj) => obj is Optional<T> other && Equals(other);
        public override int GetHashCode() => IsPresent ? EqualityComparer<T>.Default.GetHashCode(value) : 0;
        public override string ToString() => IsPresent ? $"Optional[{value}]" : "Optional.empty";

        public static bool operator ==(Optional<T> left, Optional<T> right) => left.Equals(right);
        public static bool operator !=(Optional<T> left, Optional<T> right) => !left.Equals(right);
    }
}
