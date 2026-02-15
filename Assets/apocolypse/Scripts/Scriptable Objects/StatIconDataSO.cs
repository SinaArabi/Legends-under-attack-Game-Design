using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stat Icons", menuName = "Scriptable Objects/Stat Icons", order = 1)]
public class StatIconDataSO : ScriptableObject
{
    [Header(" Data ")]
    [field: SerializeField] public StatIcon[] StatIcons { get; private set; }
}

[System.Serializable]
public struct StatIcon
{
    public Stat stat;
    public Sprite icon;
}