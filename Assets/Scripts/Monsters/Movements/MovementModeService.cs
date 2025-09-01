using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementModeService
{
    public MovementMode CurrentMode { get; private set; } = MovementMode.ConstantSpeed;

    public void SetMode(MovementMode newMode)
    {
        CurrentMode = newMode;
        Debug.Log("Movement mode switched to: " + newMode);
    }
}

