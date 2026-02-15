using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    Transform Transform { get; set; }

    void TakeDamage(int damage);
    void TakeDamage(int damage, bool isCriticalHit);
}
