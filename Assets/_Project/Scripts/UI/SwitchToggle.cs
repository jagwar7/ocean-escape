using UnityEngine;
using UnityEngine.UI;


public class SwitchToggle : MonoBehaviour
{
    [SerializeField] private Toggle toggle;
    [SerializeField] private RectTransform knob;
    [SerializeField] private Image track;

    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private Color onColor = Color.green;
    [SerializeField] private float knobOffset = 25f;

    private bool lastApplied;

    // private void Awake()
    // {
    //     if(toggle == null) toggle = GetComponent<Toggle>();
    //     lastApplied = !toggle.isOn;
    // }
    private void OnEnable()
    {
        if(toggle == null) toggle = GetComponent<Toggle>();
        lastApplied = !toggle.isOn;        
    }

    private void Update()
    {
        // IF STATE IS DIFFERENT THEN ONLY APPLY
        if(toggle.isOn != lastApplied)
        {
            Apply(toggle.isOn);            
        }
    }


    private void Apply(bool onState)
    {
        lastApplied = onState;
        if(knob != null)
        {
            knob.anchoredPosition = new Vector2(onState ? knobOffset : -knobOffset, 0f);
        }
        if(track != null)
        {
            track.color = onState ? onColor : offColor;
        }
    }

}


