using System;
using UnityEngine;

public class RsrcTracker : MonoBehaviour
{
    public static event Action getHit;
    public static event Action spellHit;

    // everything is in float to make it easier to calculate with; round it into whole numbers when displaying
    private float maxHP;
    private float maxMP;
    private float maxVajra;
    private float vajraPercent;

    private float currentHP;
    private float currentMP;
    private float currentVajra;

    private void Start()
    {
        maxHP = 100;
        maxMP = 100;
        maxVajra = maxHP;

        currentHP = maxHP;
        currentMP = maxMP;
        currentVajra = 0;
    }


    public float MaxHP()
    {
        return maxHP;
    }
    
    public void setMaxHP(float hp)
    {
        maxHP = hp;
    }
    public float MaxMP()
    {
        return maxMP;
    }

    public void setMaxMP(float mp)
    {
        maxMP = mp;
    }

    public float HP()
    {
        return currentHP;
    }

    public void setHP(float num)
    {
        currentHP = num;
    }

    public float MP()
    {
        return currentMP;
    }

    public void setMP(float num)
    {
        currentMP = num;
    }

    public float Vajra()
    {
        return currentVajra;
    }

    public void setVajra(float num)
    {
        currentVajra = num;
    }

    public void gainVajra(float num)
    {
        currentVajra += num;

        spellHit?.Invoke();
    }

    public bool hasVajra()
    {
        return currentVajra != 0;
    }

    public void TakeDamage(float dmg) 
    {
        // vajra is a barrier above HP
        float diff = currentVajra - dmg;

        if (diff > 0) // if vajra is greater than dmg taken, just subtract the difference from vajra
        {
            currentVajra -= diff;

        }
        else // otherwise, set vajra to 0 and subtract the difference from your current hp instead
        {
            currentVajra = 0;
            currentHP -= Math.Abs(diff);
        }

        // invoke take damage on getting hit by an enemy??
        getHit?.Invoke();
    }

}
