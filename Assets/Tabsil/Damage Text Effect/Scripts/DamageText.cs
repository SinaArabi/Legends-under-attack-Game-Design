using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private TextMeshPro text;
    [SerializeField] private Animator animator;

    [Header(" Movement ")]
    [SerializeField] private float moveAmplitude;
    [SerializeField] private float moveSpeed;

    [NaughtyAttributes.Button]
    private void Test()
    {
        Configure(Random.Range(1, 500).ToString());
    }

    public void Configure(string textString)
    {
        Configure(textString, Color.white);
    }

    public void Configure(string textString, Color textColor)
    {
        text.text = textString;
        text.color = textColor;
        animator.Play("Animate");   
    }
}
