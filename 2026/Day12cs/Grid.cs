namespace Day12cs
{
    internal class Grid
    {
        public Dictionary<char, Room> Rooms;
        public int Recursions;
        public int SizeSingle;
        public int SizeTotal;

        public Grid(Dictionary<char, Room> rooms, int recursions)
        {
            Rooms = rooms;
            Recursions = recursions;

            SizeSingle = rooms.First().Value.MundaneLayout[0].Count();
            SizeTotal = (int)Math.Pow(SizeSingle, recursions + 1);
        }
        public char GetAt(int x, int y)
        {
            Stack<(int,int)> stack = new();
            //stack = new Stack<(int, int)>(stack);
            for(int i = 0; i < Recursions + 1 ; i++)
            {
                stack.Push((x % SizeSingle, y % SizeSingle));
                x /= SizeSingle;
                y /= SizeSingle;
            }

            char roomName = 'T';
            while(stack.Count>0)
            {
                (int nowX, int nowY) = stack.Pop();
                if (stack.Count == 0)
                    return Rooms[roomName].MundaneLayout[nowY][nowX];
                else
                    roomName= Rooms[roomName].RecursiveLayout[nowY][nowX];
            }
            throw new Exception();
        }
    }
}