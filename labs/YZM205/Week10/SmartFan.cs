namespace Week10;

public class SmartFan : ISmartDevice
{
    public string Name { get; }
    public bool IsOn { get; private set; }
    public int Level { get; private set; }

    public SmartFan(string deviceName)
    {
        Name = deviceName;
        IsOn = false;
        Level = 1;
    }

    public void TurnOn()
    {
        IsOn = true;
    }

    public void TurnOff()
    {
        IsOn = false;
    }

    public bool SetLevel(int newLevel)
    {
        if (newLevel < 1 || newLevel > 3)
        {
            return false;
        }

        Level = newLevel;
        return true;
    }

    public string GetStatus()
    {
        string status = IsOn ? "Açık" : "Kapalı";

        return $"{Name} | Durum: {status} | Hız kademesi: {Level}";
    }
}
