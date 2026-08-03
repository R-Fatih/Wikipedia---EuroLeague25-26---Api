namespace Wikipedia___EuroLeague25_26.Shared.Entities
{
    public class WikiMatch
    {
        public int Id { get; set; }
        public string HomeTeamAbbr { get; set; } = null!;
        public string AwayTeamAbbr { get; set; } = null!;
        public string HomeTeamFull { get; set; } = null!;
        public string AwayTeamFull { get; set; } = null!;
        public string HomeTeamCountry { get; set; } = null!;
        public string AwayTeamCountry { get; set; } = null!;
        public DateTime MatchDate { get; set; }
        public string Round { get; set; } = null!;
        public string Venue { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Report { get; set; } = null!;
        public string WikiBox { get; set; } = null!;
    }
}
