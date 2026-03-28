using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Stimulus
{
    public Vector3 Position { get; protected set; }
    public float Intensity { get; protected set; } // De 1 a 100, por ejemplo
    public float CreationTime { get; protected set; }

    public Stimulus(Vector3 position, float intensity)
    {
        Position = position;
        Intensity = intensity;
        CreationTime = Time.time;
    }
}
