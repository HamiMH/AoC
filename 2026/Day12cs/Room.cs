namespace Day12cs;

public class Room
{
    public char RoomName;
    public List<string> RecursiveLayout;
    public List<string> MundaneLayout;
    public Room(char roomName, List<string> recursiveLayout, List<string> mundaneLayout)
    {
        RoomName = roomName;
        RecursiveLayout = recursiveLayout;
        MundaneLayout = mundaneLayout;
    }
}
