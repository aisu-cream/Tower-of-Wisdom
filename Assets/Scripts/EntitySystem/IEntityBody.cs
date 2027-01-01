using UnityEngine;

namespace Assets.Scripts.EntitySystem {

    public enum ApplyResult {
        Success,
        Fail
    }

    public interface IEntityBody {

        Vector3 Position();
        Vector3 Velocity();
        Bounds Bounds();

        ApplyResult Apply(IEffect effect);
        bool TryGet<T>(out T module) where T : class, IBodyModule;

    }

}