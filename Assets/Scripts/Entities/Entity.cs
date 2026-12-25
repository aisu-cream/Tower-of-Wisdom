using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EntityController))]
public class Entity : MonoBehaviour, IEntity {

    [SerializeField] float maxHealth;
    [SerializeField] float maxMana;

    float health;
    float mana;
    float vajra;
    bool dead;

    [SerializeField] EntityLayerMask entityMask;
    EntityController controller;

    readonly List<IEffect> activeEffects = new();

    IEntity currentThreat;

    void Awake() {
        controller = GetComponent<EntityController>();
        health = maxHealth;
        mana = maxMana;
        vajra = 0f;
    }

    public float GetHealth() {
        return health;
    }
    public float GetMana()
    {
        return mana;
    }
    public float GetVajra()
    {
        return vajra;
    }

    public bool IsAlive() {
        return health > 0;
    }

    public float GetInitialHealth() {
        return maxHealth;
    }
    public float GetInitialMana()
    {
        return maxMana;
    }

    EntityLayerMask IEntity.GetType() {
        return entityMask;
    }

    public Vector3 GetCenterPosition() {
        return transform.position + controller.Height / 2 * controller.CharacterUp;
    }

    public Vector3 GetBottomPosition() {
        return transform.position;
    }

    public Vector3 GetClosestPoint(in Vector3 point) {
        return controller.ClosestPoint(point);
    }

    public Vector3 GetLookDirection() {
        return controller.GetLook();
    }

    public Vector3 GetVelocity() {
        return controller.GetVelocity();
    }

    public void AlertEffect(IEffect effect) {
        if (!IsAlive()) return;
        effect.OnCompleted += RemoveEffect;
        activeEffects.Add(effect);
    }

    public void AlertThreat(IEntity entity) {
        currentThreat = entity;
    }

    void RemoveEffect(IEffect effect) {
        effect.OnCompleted -= RemoveEffect;
        activeEffects.Remove(effect);
    }

    void Die() {
        dead = true;
        Debug.Log(gameObject.name + " died.");

        foreach (var effect in activeEffects) {
            effect.OnCompleted -= RemoveEffect;
            effect.Cancel();
        }

        activeEffects.Clear();
        Destroy(gameObject);
    }

    public void TakeDamage(float damage) {
        //health -= damage;

        // vajra-compliant dmg tracking
        float diff = vajra - damage;

        if (diff > 0)
            vajra -= damage;
        else
        {
            vajra = 0;
            health -= Mathf.Abs(diff);
        }

        if (IsAlive())
                Debug.Log(health);
            else if (!dead)
                Die();
    }

    public void HealHealth(float amount) {
        if (!IsAlive()) return;
        health = Mathf.Min(maxHealth, health + amount);
    }

    public void ApplyKnockback(in Vector3 impulse) {
        throw new System.NotImplementedException();
    }
}
