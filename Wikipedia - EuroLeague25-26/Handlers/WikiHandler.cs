using Wikipedia___EuroLeague25_26.Entities;

namespace Wikipedia___EuroLeague25_26.Handlers
{
    public static class WikiHandler
    {
        private const string dataBox = @$"|{{0}}-{{1}} = 
{{{{Kapanabilir basketbol maçı kutusu
|tarih = {{2}}
|saat = {{3}}
|tur = {{4}}
|takım1 = [[{{5}}]] {{{{bayraksimge|{{11}}}}}}
|takım1sayısı = 
|takım2 = {{{{bayraksimge|{{12}}}}}} [[{{6}}]]
|takım2sayısı = 
|rapor = {{10}} 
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
|yer = [[{{8}}]], [[{{9}}]]
|salon = [[{{7}}]]
|seyirci = 
|hakemler = 
|ap = 
}}}}

";

        public static string CreateMatchBox(this WikiMatch match)
        {
            match.MatchDate = match.MatchDate.AddHours(3);
            var matchDay = match.MatchDate.Day;
            var matchYear = match.MatchDate.Year;
            var matchMonth = match.MatchDate.Month;
            var data= string.Format(dataBox,
                match.HomeTeamAbbr,
                match.AwayTeamAbbr,
                $"{{Başlangıç tarihi|{matchYear}|{matchMonth}|{matchDay}}}",
                match.MatchDate.ToString("HH.mm"),
                match.Round.Replace("Round ",""),
                match.HomeTeamFull,
                match.AwayTeamFull,
                match.Venue,
                match.City,
                match.Country,
                "https://www.euroleaguebasketball.net/tr/euroleague/game-center/2025-26/-/E2025/"+ match.Id,
                match.HomeTeamCountry,
                match.AwayTeamCountry
                );
            return data.Replace("{", "{{").Replace("}", "}}").Replace("|ap = ", "|ap = {{{2|B}}}");
        }
    }
}
