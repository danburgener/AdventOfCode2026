namespace AdventOfCode2026
{
    public class Day01 : IDay
    {
        private readonly string _fileDayName = "One";
        public string GetName() => "Day 01";

        public async Task<long> One()
        {
            var data = await Common.ReadFile(_fileDayName, "One");
            return await CalculateProduct(data, 3, true);
        }

        public async Task<long> Two()
        {
            var data = await Common.ReadFile(_fileDayName, "Two");
            return await CalculateProduct(data, 3, false);
        }

        public async Task<long> CalculateProduct(string[] data, int idCount, bool descending)
        {
            var parsedList = data.GroupBy(x => x).Select(x => new { Value = long.Parse(x.Key), Count = x.Count() });
            if (descending)
                parsedList = parsedList.OrderByDescending(x => x.Count);
            else
                parsedList = parsedList.OrderBy(x => x.Count);
            return parsedList.Take(idCount).Select(x => x.Value).Aggregate((x, y) => x * y);
        }
    }
}
