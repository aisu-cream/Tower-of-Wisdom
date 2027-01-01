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

    public class EntityBody : MonoBehaviour, IEntityBody {



    }

    public abstract class SkeletalEntityBody : IEntityBody {

        readonly IDictionary<Type, IBodyModule> modules;
        readonly ICollection<IEffect> effectQueue;

        SkeletalEntityBody(IDictionary<Type, IBodyModule> modules) {
            this.modules = modules;
            effectQueue = new List<IEffect>();
        }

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

    }

}