public class MovementModeService
{
    public MovementMode CurrentMode { get; private set; } = MovementMode.ConstantSpeed;

    public void SetMode(MovementMode newMode)
    {
        CurrentMode = newMode;
    }
}