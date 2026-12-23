namespace BrightLasers.Patches;

using System;
using UnityEngine;

public sealed class LaserBeamColorCycle : MonoBehaviour
{
    public LaserBeamColorCycle(IntPtr pointer) : base(pointer)
    {
    }

    private void LateUpdate()
    {
        LaserBeamVisuals.AnimateColors();
    }
}
