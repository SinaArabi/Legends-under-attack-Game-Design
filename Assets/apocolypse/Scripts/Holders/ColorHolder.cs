using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorHolder : MonoBehaviour
{
    public static ColorHolder instance;

    [Header(" Data ")]
    [SerializeField] private PaletteSO colorData;

    // I could have done that too
    /*
    public static Color[] myColors = 
    {
        new Color(0,0,0,0),
        new Color(0,0,0,0),
        new Color(0,0,0,0),
        new Color(0,0,0,0),
    };
    */

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public static Color GetColor(int level)
    {
        return instance.colorData.RarityColors[level];
    }    
    
    public static Color GetOutlineColor(int level)
    {
        return instance.colorData.RarityOutlineColors[level];
    }
}
