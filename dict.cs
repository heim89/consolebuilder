var studentScores = new Dictionary<string,int>
{
{"Aarav",88},
{"Priya",94},
{"Priya",90}
};
foreach(var entry in studentScores)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");

}