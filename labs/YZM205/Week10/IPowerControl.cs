namespace Week10;


public interface IPowerControl
{
    bool IsOn { get; }

    void TurnOn();
    void TurnOff();
}
