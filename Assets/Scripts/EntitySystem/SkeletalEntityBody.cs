using Assets.Scripts.Utils;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Assets.Scripts.EntitySystem {

    public interface IEntityMover {

        Vector3 Position();
        Vector3 Velocity();
        void SetMovement(in Vector3 targetVelocity, float moveControlDegree);
        void AddVelocity(in Vector3 deltaVelocity);

    }

    public class SkeletalEntityBody : IEntityBody {

        readonly Collider collider;
        readonly EntityController controller;

        readonly IDictionary<Type, IBodyModule> modules;
        readonly ICollection<IEffect> effectQueue;

        SkeletalEntityBody(MonoBehaviour mb, IDictionary<Type, IBodyModule> modules) {
            this.mb = mb;
            this.modules = modules;

            collider = CSharpUtils.RequireNonNull(mb.GetComponent<Collider>(), "The entity must have a collider");
            controller = CSharpUtils.RequireNonNull(mb.GetComponent<EntityController>(), "The entity must have an entity controller");
            
            effectQueue = new List<IEffect>();
        }

        public Bounds Bounds() => collider.bounds;

        public Vector3 Position() => mb.transform.position;

        public Vector3 Velocity() => controller.GetVelocity();

        public ApplyResult Apply(IEffect effect) {
            effect.OnCompleted += RemoveFromQueue;
            effectQueue.Add(effect);
            effect.Start(this);
            return ApplyResult.Success;
        }

        void RemoveFromQueue(IEffect effect) {
            effect.OnCompleted -= RemoveFromQueue;
            effectQueue.Remove(effect);
        }

        public bool TryGet<T>(out T module) where T : class, IBodyModule {
            if (modules.TryGetValue(typeof(T), out IBodyModule found)) {
                module = (T) found;
                return true;
            }

            module = null;
            return false;
        }

        public class Builder {

            readonly MonoBehaviour mb;
            readonly IDictionary<Type, IBodyModule> modules;

            public Builder(MonoBehaviour mb) {
                this.mb = mb;
                modules = new Dictionary<Type, IBodyModule>();
            }

            public Builder AddModule<T>(T module) where T : class, IBodyModule {
                modules.Add(typeof(T), CSharpUtils.RequireNonNull(module, $"{typeof(T).Name} module is null"));
                return this;
            }

            public SkeletalEntityBody Build() {
                return new SkeletalEntityBody(mb, new Dictionary<Type, IBodyModule>(modules));
            }

        }
    }

}