namespace Week10;

public interface ISmartDevice :
    IPowerControl,
    ILevelControl,
    IStatusProvider
{
    string Name { get; }
}

