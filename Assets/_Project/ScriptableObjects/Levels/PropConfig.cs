using System.Collections.Generic;
using UnityEngine;


public enum PropPositionSide
{
    Left,
    Right,
    Both
}

[System.Serializable]
public class PropRule
{
    [Tooltip("Drag and Drop prop object.")]
    public GameObject propPrefab;
    public PropPositionSide propSide;

    [Tooltip("A specific range on left side where the item will be spawned.")]
    public float maxLeft;
    public float minLeft;

    [Tooltip("A specific range on the right side where the item will be spawned")]
    public float maxRight;
    public float minRight;
}


[CreateAssetMenu(fileName ="PropConfig", menuName ="Ocean Escape/Prop Config", order =1)]
public class PropConfig : ScriptableObject
{
    public List<PropRule> propRules = new List<PropRule>();
}