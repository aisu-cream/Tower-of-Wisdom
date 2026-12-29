using UnityEngine;

namespace Assets.EntitySystem {

    public interface IEffect {

    }

    public enum ApplyResult {
        Success,
        Fail
    }

    public interface IEntityBody {

        Vector3 Position { get; }
        Vector3 Velocity { get; }
        Bounds Bounds { get; }

        ApplyResult Apply(IEffect effect);
        bool TryGet<T>(out T module) where T : class, IEntityBodyModule;

    }

}