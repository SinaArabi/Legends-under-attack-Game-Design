using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Palette", menuName = "Scriptable Objects/New Palette", order = 1)]
public class PaletteSO : ScriptableObject
{
    [field: SerializeField] public Color[] RarityColors         { get; private set; }
    [field: SerializeField] public Color[] RarityOutlineColors  { get; private set; }
}
