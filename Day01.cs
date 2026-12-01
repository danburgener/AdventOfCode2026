namespace AdventOfCode2026
{
    public class Day01 : IDay
    {
        private readonly string _fileDayName = "One";
        public string GetName() => "Day 01";

        public async Task<long> One()
        {
            var data = await Common.ReadFile(_fileDayName, "One");
            return 0;
        }

        public async Task<long> Two()
        {
            var data = await Common.ReadFile(_fileDayName, "Two");
            return 0;
        }
    }
}
