namespace Wikipedia___EuroLeague25_26.Shared.Entities
{
    public class Rootobject
    {
        public string? status { get; set; }
        public Datum[]? data { get; set; }
        public Metadata? metadata { get; set; }
    }

    public class Metadata
    {
        public string? createdAt { get; set; }
        public int pageItems { get; set; }
        public int totalItems { get; set; }
        public int totalPages { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public string? sort { get; set; }
    }

    public class Datum
    {
        public string? id { get; set; }
        public string? identifier { get; set; }
        public int code { get; set; }
        public Season? season { get; set; }
        public Competition? competition { get; set; }
        public Group? group { get; set; }
        public Phasetype? phaseType { get; set; }
        public Round? round { get; set; }
        public DateTime date { get; set; }
        public string? status { get; set; }
        public object? minute { get; set; }
        public object? remainingTime { get; set; }
        public object? quarter { get; set; }
        public object? quarterMinute { get; set; }
        public Home? home { get; set; }
        public Away? away { get; set; }
        public object? referees { get; set; }
        public Venue? venue { get; set; }
        public bool confirmedDate { get; set; }
        public bool confirmedTime { get; set; }
        public int audience { get; set; }
        public bool audienceConfirmed { get; set; }
        public Broadcaster[]? broadcasters { get; set; }
    }

    public class Season
    {
        public string? code { get; set; }
        public string? name { get; set; }
        public string? alias { get; set; }
        public int year { get; set; }
    }

    public class Competition
    {
        public string? code { get; set; }
        public string? name { get; set; }
    }

    public class Group
    {
        public string? id { get; set; }
        public string? name { get; set; }
        public int order { get; set; }
    }

    public class Phasetype
    {
        public string? code { get; set; }
        public string? name { get; set; }
        public string? alias { get; set; }
        public bool isGroupPhase { get; set; }
    }

    public class Round
    {
        public int round { get; set; }
        public string? name { get; set; }
        public string? alias { get; set; }
    }

    public class Home
    {
        public string? code { get; set; }
        public string? name { get; set; }
        public string? abbreviatedName { get; set; }
        public string? tla { get; set; }
        public int score { get; set; }
        public int standingsScore { get; set; }
        public Quarters? quarters { get; set; }
        public Coach? coach { get; set; }
        public Imageurls? imageUrls { get; set; }
        public string? editorialName { get; set; }
    }

    public class Quarters
    {
        public int q1 { get; set; }
        public int q2 { get; set; }
        public int q3 { get; set; }
        public int q4 { get; set; }
        public object? ot1 { get; set; }
        public object? ot2 { get; set; }
        public object? ot3 { get; set; }
        public object? ot4 { get; set; }
        public object? ot5 { get; set; }
    }

    public class Coach
    {
        public string? code { get; set; }
        public string? name { get; set; }
    }

    public class Imageurls
    {
        public string? crest { get; set; }
    }

    public class Away
    {
        public string? code { get; set; }
        public string? name { get; set; }
        public string? abbreviatedName { get; set; }
        public string? tla { get; set; }
        public int score { get; set; }
        public int standingsScore { get; set; }
        public Quarters1? quarters { get; set; }
        public Coach1? coach { get; set; }
        public Imageurls1? imageUrls { get; set; }
        public string? editorialName { get; set; }
    }

    public class Quarters1
    {
        public int q1 { get; set; }
        public int q2 { get; set; }
        public int q3 { get; set; }
        public int q4 { get; set; }
        public object? ot1 { get; set; }
        public object? ot2 { get; set; }
        public object? ot3 { get; set; }
        public object? ot4 { get; set; }
        public object? ot5 { get; set; }
    }

    public class Coach1
    {
        public string? code { get; set; }
        public string? name { get; set; }
    }

    public class Imageurls1
    {
        public string? crest { get; set; }
    }

    public class Venue
    {
        public string? code { get; set; }
        public string? name { get; set; }
        public int capacity { get; set; }
        public string? address { get; set; }
        public string? notes { get; set; }
    }

    public class Broadcaster
    {
        public string? name { get; set; }
        public string? countryCode { get; set; }
        public string? linkUrl { get; set; }
        public string? imageUrl { get; set; }
    }
}
