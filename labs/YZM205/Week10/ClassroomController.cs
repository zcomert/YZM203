namespace Week10;

public class ClassroomController
{
    private ISmartDevice[] devices;

    public ClassroomController(ISmartDevice[] inputDevices)
    {
        devices = inputDevices;
    }

    public void TurnAllOn()
    {
        foreach (ISmartDevice device in devices)
        {
            device.TurnOn();
        }
    }

    public void TurnAllOff()
    {
        foreach (ISmartDevice device in devices)
        {
            device.TurnOff();
        }
    }

    public void DisplayStatuses()
    {
        foreach (ISmartDevice device in devices)
        {
            Console.WriteLine(device.GetStatus());
        }
    }
}
