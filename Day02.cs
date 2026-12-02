namespace AdventOfCode2026
{
    public class Day02 : IDay
    {
        const char red = 'r';
        const char yellow = 'y';
        const char green = 'g';
        const char blue = 'b';
        const char violet = 'v';
        const char orange = 'o';
        char[] waypointsPattern = { red, orange, yellow, green, blue, violet };
        private readonly string _fileDayName = "Two";
        public string GetName() => "Day 02";

        public async Task<long> One()
        {
            var data = await Common.ReadFile(_fileDayName, "One");
            var program = data[0].ToCharArray();
            long distance = 0;
            List<char> currentWaypoints = waypointsPattern.Skip(1).ToList();
            foreach (var color in program)
            {
                var index = currentWaypoints.IndexOf(color);
                if (index == -1)
                {
                    currentWaypoints = currentWaypoints.Concat(waypointsPattern).ToList();
                    index = currentWaypoints.IndexOf(color);
                }
                distance += index + 1;
                currentWaypoints.RemoveRange(0, index + 1);
            }
            return distance;
        }

        public async Task<long> Two()
        {
            var data = await Common.ReadFile(_fileDayName, "Two");
            var program = data[0].ToCharArray();
            long distance = 0;
            List<char> currentWaypoints = waypointsPattern.Skip(1).ToList();
            foreach (var color in program)
            {
                var index = currentWaypoints.IndexOf(color);
                if (index == -1)
                {
                    currentWaypoints = currentWaypoints.Concat(waypointsPattern).ToList();
                    index = currentWaypoints.IndexOf(color);
                }
                distance += index + 1;
                currentWaypoints.RemoveRange(0, index + 1);
            }
            return distance;
        }
    }
}
