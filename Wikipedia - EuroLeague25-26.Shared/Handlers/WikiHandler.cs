using Wikipedia___EuroLeague25_26.Shared.Entities;

namespace Wikipedia___EuroLeague25_26.Shared.Handlers
{
    public static class WikiHandler
    {
        private const string dataBoxTR = @"|{0}-{1} = 
{{{{Kapanabilir basketbol maçı kutusu
|tarih = {2}
|saat = {3}
|tur = {4}
|takım1 = [[{5}]] {11}
|takım1sayısı = 
|takım2 = {12} [[{6}]]
|takım2sayısı = 
|rapor = {10} 
|Ç1 = 
|Ç2 = 
|Ç3 = 
|Ç4 = 
|sayı1 = 
|ribaund1 = 
|asist1 = 
|vp1 = 
|sayı2 = 
|ribaund2 = 
|asist2 = 
|vp2 = 
|yer = {8}
|salon = {7}
|seyirci = 
|hakemler = 
|ap = {{{{2|B}}}}
}}}}

";

        private const string dataBoxEN = @"|{0}-{1} = 
{{{{Basketball box
|date = {2}
|time = {3}
|round = {4}
|team1 = [[{5}]] {11}
|score1 = 
|team2 = {12} [[{6}]]
|score2 = 
|report = {10}
|Q1 = 
|Q2 = 
|Q3 = 
|Q4 = 
|OT = 
|points1 = 
|rebounds1 = 
|assist1 = 
|otherstat1 = 
|points2 = 
|rebounds2 = 
|assist2 = 
|otherstat2 = 
|place = {8}
|arena = {7}
|attendance = 
|referee = 
|TV = 
|series = 
}}}}

";

        public static string CreateMatchBox(this WikiMatch match, string compCode = "E", string langCode = "TR")
        {
            var matchDate = match.MatchDate.AddHours(3);
            var matchDay = matchDate.Day;
            var matchYear = matchDate.Year;
            var matchMonth = matchDate.Month;

            bool isEnglish = langCode.Equals("EN", StringComparison.OrdinalIgnoreCase);

            string reportUrl = compCode.Equals("U", StringComparison.OrdinalIgnoreCase)
                ? $"https://www.euroleaguebasketball.net/tr/eurocup/game-center/2026-27/-/U2026/{match.Id}"
                : $"https://www.euroleaguebasketball.net/tr/euroleague/game-center/2026-27/-/E2026/{match.Id}";

            var roundText = match.Round?.Replace("Round ", "") ?? "";

            // Salon temizleme
            string venueText = "";
            if (!string.IsNullOrWhiteSpace(match.Venue) &&
                !match.Venue.Equals("To Be Confirmed", StringComparison.OrdinalIgnoreCase) &&
                !match.Venue.Equals("[[To Be Confirmed]]", StringComparison.OrdinalIgnoreCase))
            {
                var cleanVenue = match.Venue.Trim('[', ']', ' ');
                if (!string.IsNullOrWhiteSpace(cleanVenue) && !cleanVenue.Equals("To Be Confirmed", StringComparison.OrdinalIgnoreCase))
                {
                    venueText = $"[[{cleanVenue}]]";
                }
            }

            // Yer (Şehir, Ülke) temizleme
            var cityClean = match.City?.Trim('[', ']', ' ') ?? "";
            var countryClean = match.Country?.Trim('[', ']', ' ') ?? "";

            string placeText = "";
            if (!string.IsNullOrWhiteSpace(cityClean) && !string.IsNullOrWhiteSpace(countryClean))
            {
                placeText = $"[[{cityClean}]], [[{countryClean}]]";
            }
            else if (!string.IsNullOrWhiteSpace(cityClean))
            {
                placeText = $"[[{cityClean}]]";
            }
            else if (!string.IsNullOrWhiteSpace(countryClean))
            {
                placeText = $"[[{countryClean}]]";
            }

            // Bayrak şablonu hazırlama
            string flagTemplateName = isEnglish ? "flagicon" : "bayraksimge";

            string homeFlag = !string.IsNullOrWhiteSpace(match.HomeTeamCountry)
                ? $"{{{{{flagTemplateName}|{match.HomeTeamCountry}}}}}"
                : "";

            string awayFlag = !string.IsNullOrWhiteSpace(match.AwayTeamCountry)
                ? $"{{{{{flagTemplateName}|{match.AwayTeamCountry}}}}}"
                : "";

            if (isEnglish)
            {
                var dateStr = $"{{{{Start date|{matchYear}|{matchMonth}|{matchDay}}}}}";
                return string.Format(dataBoxEN,
                    match.HomeTeamAbbr,
                    match.AwayTeamAbbr,
                    dateStr,
                    matchDate.ToString("HH.mm"),
                    roundText,
                    match.HomeTeamFull,
                    match.AwayTeamFull,
                    venueText,
                    placeText,
                    "",
                    reportUrl,
                    homeFlag,
                    awayFlag
                );
            }
            else
            {
                var dateStr = $"{{{{Başlangıç tarihi|{matchYear}|{matchMonth}|{matchDay}}}}}";
                return string.Format(dataBoxTR,
                    match.HomeTeamAbbr,
                    match.AwayTeamAbbr,
                    dateStr,
                    matchDate.ToString("HH.mm"),
                    roundText,
                    match.HomeTeamFull,
                    match.AwayTeamFull,
                    venueText,
                    placeText,
                    "",
                    reportUrl,
                    homeFlag,
                    awayFlag
                );
            }
        }
    }
}
