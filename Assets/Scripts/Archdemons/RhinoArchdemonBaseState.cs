using UnityEngine;

public abstract class RhinoArchdemonBaseState
{
    public abstract void EnterState(RhinoArchdemonStateManager rhino);
    public abstract void UpdateState(RhinoArchdemonStateManager rhino);
}
