namespace Week10;

public interface ILevelControl
{
    int Level { get; }

    bool SetLevel(int newLevel);
}
