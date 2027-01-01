using System;

namespace Assets.Scripts.EntitySystem {
    public interface IEffect {
        void Start(IEntityBody target);
        void Cancel();
        event Action<IEffect> OnCompleted;
    }

}