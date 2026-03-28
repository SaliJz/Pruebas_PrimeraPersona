using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualStimulus : Stimulus
{
    public Transform Target { get; private set; }
    public VisualStimulus(Transform target, Vector3 pos, float intensity) : base(pos, intensity)
    {
        Target = target;
    }
}
