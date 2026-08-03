import json
import openpyxl

teams_path = r"d:\repos\Wikipedia - EuroLeague25-26 - Api\Wikipedia - EuroLeague25-26.Console\euroleagueteams.json"
venues_path = r"d:\repos\Wikipedia - EuroLeague25-26 - Api\Wikipedia - EuroLeague25-26.Console\euroleaguevenues.json"

# --- TEAMS ---
with open(teams_path, "r", encoding="utf-8") as f:
    teams_data = json.load(f)

for t in teams_data:
    if "wikiNameEN" not in t or not t["wikiNameEN"]:
        wiki_tr = t.get("wikiName", "")
        if "SK|Anadolu Efes" in wiki_tr:
            t["wikiNameEN"] = "Anadolu Efes S.K.|Anadolu Efes"
        elif "AS Monaco BC" in wiki_tr:
            t["wikiNameEN"] = "AS Monaco Basket|Monaco"
        elif "Saski Baskonia" in wiki_tr:
            t["wikiNameEN"] = "Saski Baskonia|Baskonia"
        elif "KK Crvena zvezda" in wiki_tr:
            t["wikiNameEN"] = "KK Crvena zvezda|Crvena zvezda Meridianbet"
        elif "Fenerbahçe (basketbol takımı)" in wiki_tr:
            t["wikiNameEN"] = "Fenerbahçe Basketball|Fenerbahçe Beko"
        elif "LDLC ASVEL" in wiki_tr:
            t["wikiNameEN"] = "LDLC ASVEL|ASVEL"
        elif "Maccabi Tel Aviv BC" in wiki_tr:
            t["wikiNameEN"] = "Maccabi Tel Aviv B.C.|Maccabi Playtika Tel Aviv"
        elif "Olimpia Milano" in wiki_tr:
            t["wikiNameEN"] = "EA7 Emporio Armani Milan|EA7 Emporio Armani Milan"
        elif "Olimpiakos BC" in wiki_tr:
            t["wikiNameEN"] = "Olympiacos B.C.|Olympiacos"
        elif "Panathinaikos BC" in wiki_tr:
            t["wikiNameEN"] = "Panathinaikos B.C.|Panathinaikos AKTOR"
        elif "Paris Basketball" in wiki_tr:
            t["wikiNameEN"] = "Paris Basketball"
        elif "KK Partizan" in wiki_tr:
            t["wikiNameEN"] = "KK Partizan|Partizan Mozzart Bet"
        elif "Real Madrid Baloncesto" in wiki_tr:
            t["wikiNameEN"] = "Real Madrid Baloncesto|Real Madrid"
        elif "Virtus Pallacanestro Bologna" in wiki_tr:
            t["wikiNameEN"] = "Virtus Bologna|Virtus Segafredo Bologna"
        elif "BC Žalgiris" in wiki_tr:
            t["wikiNameEN"] = "BC Žalgiris|Žalgiris"
        elif "FC Bayern Munich (basketbol)" in wiki_tr:
            t["wikiNameEN"] = "FC Bayern Munich (basketball)|FC Bayern Munich"
        elif "FC Barcelona (basketbol)" in wiki_tr:
            t["wikiNameEN"] = "FC Barcelona Basquet|FC Barcelona"
        elif "ALBA Berlin" in wiki_tr:
            t["wikiNameEN"] = "ALBA Berlin"
        else:
            t["wikiNameEN"] = t.get("name", wiki_tr)

with open(teams_path, "w", encoding="utf-8") as f:
    json.dump(teams_data, f, ensure_ascii=False, indent=2)

wb_teams = openpyxl.Workbook()
ws_teams = wb_teams.active
ws_teams.title = "Teams"
headers_teams = ["code", "name", "abbreviatedName", "tvCode", "countryCode", "wikiName", "wikiNameEN", "wikiShort", "city"]
ws_teams.append(headers_teams)

for t in teams_data:
    ws_teams.append([
        t.get("code", ""),
        t.get("name", ""),
        t.get("abbreviatedName", ""),
        t.get("tvCode", ""),
        t.get("countryCode", ""),
        t.get("wikiName", ""),
        t.get("wikiNameEN", ""),
        t.get("wikiShort", ""),
        t.get("city", "")
    ])

excel_teams_path = r"d:\repos\Wikipedia - EuroLeague25-26 - Api\Wikipedia - EuroLeague25-26.Console\euroleagueteams.xlsx"
wb_teams.save(excel_teams_path)

# --- VENUES ---
with open(venues_path, "r", encoding="utf-8") as f:
    venues_data = json.load(f)

for v in venues_data:
    if "wikiNameEN" not in v or not v["wikiNameEN"]:
        wiki_tr = v.get("wikiName", "")
        # English venue mapping
        if "Nikos Galis Olimpik Kapalı Spor Salonu" in wiki_tr:
            v["wikiNameEN"] = "O.A.K.A. Arena|Telekom Center Athens"
        elif "Virtus Arena" in wiki_tr:
            v["wikiNameEN"] = "Virtus Arena"
        elif "Allianz Cloud Arena" in wiki_tr:
            v["wikiNameEN"] = "Allianz Cloud Arena"
        elif "Palau Blaugrana" in wiki_tr:
            v["wikiNameEN"] = "Palau Blaugrana"
        elif "Stark Arena" in wiki_tr:
            v["wikiNameEN"] = "Stark Arena|Belgrade Arena"
        elif "SAP Garden" in wiki_tr:
            v["wikiNameEN"] = "SAP Garden"
        elif "Astroballe" in wiki_tr:
            v["wikiNameEN"] = "Astroballe"
        elif "Zalgirio Arena" in wiki_tr:
            v["wikiNameEN"] = "Žalgiris Arena"
        elif "Buesa Arena" in wiki_tr:
            v["wikiNameEN"] = "Fernando Buesa Arena"
        elif "Peace and Friendship Stadium" in wiki_tr:
            v["wikiNameEN"] = "Peace and Friendship Stadium"
        elif "Menora Mivtachim Arena" in wiki_tr:
            v["wikiNameEN"] = "Menora Mivtachim Arena"
        elif "WiZink Center" in wiki_tr:
            v["wikiNameEN"] = "WiZink Center"
        elif "Sinan Erdem Spor Salonu" in wiki_tr:
            v["wikiNameEN"] = "Sinan Erdem Dome"
        elif "Ülker Spor ve Etkinlik Salonu" in wiki_tr:
            v["wikiNameEN"] = "Ülker Sports and Event Hall"
        elif "Salle Gaston Medecin" in wiki_tr:
            v["wikiNameEN"] = "Salle Gaston Médecin"
        elif "adidas Arena" in wiki_tr:
            v["wikiNameEN"] = "Adidas Arena"
        elif "ALBA Berlin" in wiki_tr:
            v["wikiNameEN"] = "Uber Arena"
        elif "Aleksandar Nikolic Hall" in wiki_tr:
            v["wikiNameEN"] = "Aleksandar Nikolić Hall"
        else:
            v["wikiNameEN"] = v.get("name", wiki_tr)

with open(venues_path, "w", encoding="utf-8") as f:
    json.dump(venues_data, f, ensure_ascii=False, indent=2)

wb_venues = openpyxl.Workbook()
ws_venues = wb_venues.active
ws_venues.title = "Venues"
headers_venues = ["code", "name", "wikiName", "wikiNameEN", "city", "country"]
ws_venues.append(headers_venues)

for v in venues_data:
    ws_venues.append([
        v.get("code", ""),
        v.get("name", ""),
        v.get("wikiName", ""),
        v.get("wikiNameEN", ""),
        v.get("city", ""),
        v.get("country", "")
    ])

excel_venues_path = r"d:\repos\Wikipedia - EuroLeague25-26 - Api\Wikipedia - EuroLeague25-26.Console\euroleaguevenues.xlsx"
wb_venues.save(excel_venues_path)
print("Updated teams and venues JSON/Excel with English venue names.")
