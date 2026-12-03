namespace Week10;

public class SmartLight : ISmartDevice
{
    public string Name { get; }
    public bool IsOn { get; private set; }
    public int Level { get; private set; }

    public SmartLight(string deviceName)
    {
        Name = deviceName;
        IsOn = false;
        Level = 50;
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
        if (newLevel < 0 || newLevel > 100)
        {
            return false;
        }

        Level = newLevel;
        return true;
    }

    public string GetStatus()
    {
        string status = IsOn ? "Açık" : "Kapalı";

        return $"{Name} | Durum: {status} | Parlaklık: %{Level}";
    }
}

