using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HapticFeedback : MonoBehaviour
{
    private void Awake()
    {
        RangeWeapon.onBulletShot += BulletShotCallback;
    }

    private void OnDestroy()
    {
        RangeWeapon.onBulletShot -= BulletShotCallback;
    }

    private void BulletShotCallback()
    {
        CandyCoded.HapticFeedback.HapticFeedback.LightFeedback();
    }
}
