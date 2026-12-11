# Pontozólap

**Név:** Somogyi Náron Örs
**Neptun:** ANXBWQ

## Projekt rövid leírása

Túraútvonal-kereső webalkalmazás Magyarország 14 középhegységére. Az adatbázis (Azure SQL) 84 jelzett turistautat és 45 kulcsos-, illetve menedékházat tartalmaz OpenStreetMap-adatokból.

A weboldalon az útvonalak táblázatban jelennek meg, névre vagy tájegységre szűrhetők, és oszloponként rendezhetők. Egy útvonalra kattintva megjelenik a kiinduló- és végpontja (regexszel kinyerve a névből), valamint a kiindulóponthoz legközelebbi szállás (haversine-távolsággal számolva). A részletek panelen új ház vehető fel a tájegységbe, a legközelebbi ház pedig törölhető.

Ugyanezek az adatműveletek MCP-szerveren keresztül is elérhetők (`/mcp`).

## Hozott anyagok

- SQL adatbázis
- Scaffold-DbContext parancs
- `wwwroot`: `index.html`, `style.css`, `hozott.js`

---

## Saját Adatbázis

**3x1p** Az alkalmazásban használt táblánként pont (Regions, Trails, Huts)

A három tábla a Scaffold által generált modellosztályokban (Region, Trail, Hut), az API válaszaiban pedig együtt látszanak (a `regionName` a Regions táblából jön):

![Táblák – generált modellek](img/scaffold.jpg)
![Táblák – adatok az API-ból](img/api-get-trail.jpg)

**1p** Az adatbázis tartalmaz Constraint-eket (min 2)

Constraintek: `CK_Trails_Difficulty` (1–5), `CK_Trails_Length` (> 0), `CK_Trails_InHungary`, `CK_Huts_InHungary`, `CK_Regions_InHungary` (koordináta Magyarországon belül), `CK_Huts_Capacity` (> 0), `UQ_Regions_Name`, valamint két idegen kulcs.

Egy Magyarországon kívüli koordinátájú ház (lat = 60) felvételét a `CK_Huts_InHungary` CHECK constraint elutasítja:

![Constraint – Visual Studio kivétel](img/db-constraint.jpg)
![Constraint – API válasz](img/db-constraint-api.jpg)

**1p** Az adatbázis adatainak forrásmegjelölése

Az utak és a házak adatai az OpenStreetMap-ből származnak (© OpenStreetMap contributors, ODbL licenc), az Overpass Turbo felületén lekérdezve:

1. A `Regions` táblát kézzel állítottam össze: 14 magyar középhegység a középpontjuk közelítő koordinátájával.
2. Az Overpass Turbo-ban lekérdeztem a tájegységek 12 km-es körzetében lévő túraútvonalakat (`route=hiking` relációk), valamint Magyarország összes kulcsos- és menedékházát (`tourism=wilderness_hut`, `alpine_hut`), és JSON-ként exportáltam őket.
3. Egy Python scripttel INSERT utasításokat generáltam belőlük:
   - minden elemet a legközelebbi tájegységhez rendeltem (haversine-távolság, max. 25 km),
   - az utak hosszát a vonalgeometriából számoltam,
   - a nehézséget (1–5) a hosszból becsültem,
   - a magyar OSM `jel` taget turistajellé alakítottam (pl. `z3` → `Z▲`),
   - tájegységenként legfeljebb 6 utat és 6 házat tartottam meg.
4. A scripteket Azure SQL Database-en futtattam le.

**2p** Az adatbázis saját Azure SQL szerveren van

![Azure – SQL adatbázisok](img/azure-lista.jpg)
![Azure – Tura-DB](img/azure.jpg)

Részösszeg: 7p
Eddig: 7p

## Egyéb, extra

**2p** Regex alkalmazása validáláson túl

`Algorithms/TrailNameParser.cs` (7. és 9. sor): az útnévből kinyeri a kiinduló- és végpontot, például „S (Nagybörzsöny – Kismaros)” → Nagybörzsöny, Kismaros. Használat: `TrailsController.cs` 59. sor.

A `GET api/trails/67` válaszában a `from` és a `to` mező a regexszel kinyert kiinduló- és végpont:

![Regex](img/api-get-trail.jpg)

**1p** Scaffold-DbContext használata

![Scaffold](img/scaffold.jpg)

Részösszeg: 3p
Eddig: 10p

## Bonyolultabb algoritmus használata értelmes feladatra

**1p** Az algoritmus egy önállóan értelmezhető egységet képez, az alkalmazástól függetlenül

`Algorithms/GeoMath.cs`: statikus osztály, egyetlen publikus metódussal (`HaversineKm`), amely két koordinátapár távolságát adja km-ben. Bármely más alkalmazásban újrahasználható.

**1p** Az algoritmus értelmes szerepet kap az alkalmazásban, és nem lehet beépített megoldásokra kicserélni, nincs túlbonyolítva

Az útvonal kiindulópontjához megkeresi a legközelebbi szállást (`TrailsController.cs` 78–106. sor, `GET api/trails/{id}/nearest-hut`). A projekt alatt futó .NET 10-ben nincs beépített gömbi távolságszámítás.

**1p** Az algoritmus az adatbázis adataira épít

Az útvonal kiindulópontja (`Trails.StartLat`, `StartLon`) és a házak koordinátái (`Huts.Lat`, `Lon`) az adatbázisból jönnek.

**1p** Az algoritmus (8. osztályig nem tanított) matematikai képletet is alkalmaz

Haversine-képlet (gömbi trigonometria): https://en.wikipedia.org/wiki/Haversine_formula

a = sin²(Δφ/2) + cos φ₁ · cos φ₂ · sin²(Δλ/2)
d = 2R · arcsin(√a), ahol R = 6371 km

![Algoritmus – API](img/api-nearest-hut.jpg)
![Algoritmus – weboldal](img/web-reszletek.jpg)

Részösszeg: 4p
Eddig: 14p

## ASP .NET

**2p** program.cs beállítása wwwroot mappában tárolt statikus tartalmak megosztására

`Program.cs` 28–29. sor (`UseDefaultFiles`, `UseStaticFiles`).

![Weboldal](img/web-tablazat.jpg)

Részösszeg: 2p
Eddig: 16p

## API végpontok

A végpontokat a Swagger UI-ban teszteltem:

![Swagger](img/api-swagger.jpg)

**3p** Teljes SQL tábla adatainak szolgáltatása API végponton keresztül (`GET api/trails` – `TrailsController.cs` 20. sor)

![GET trails](img/api-get-trails.jpg)

**2x2p** SQL tábla egy választható rekordjának szolgáltatása API végponton keresztül (`GET api/trails/{id}` – `TrailsController.cs` 38. sor; `GET api/huts/{id}` – `HutsController.cs` 19. sor)

![GET trail](img/api-get-trail.jpg)
![GET hut](img/api-get-hut.jpg)

**3p** SQL tábla egy választható rekordjának törlése (`DELETE api/huts/{id}` – `HutsController.cs` 78. sor)

![DELETE hut](img/api-delete-hut.jpg)

**5p** Új rekord felvétele HttpPost metóduson keresztül SQL táblába (`POST api/huts` – `HutsController.cs` 38. sor)

![POST hut – kérés](img/api-post-hut-keres.jpg)
![POST hut – válasz](img/api-post-hut.jpg)

**2x3p** Rekord módosítása HttpPost metóduson keresztül SQL táblában (`POST api/trails/{id}/difficulty` – `TrailsController.cs` 63. sor; `POST api/huts/{id}/capacity` – `HutsController.cs` 61. sor)

![POST difficulty](img/api-post-difficulty.jpg)
![POST capacity](img/api-post-capacity.jpg)

Részösszeg: 21p
Eddig: 37p

## Model Context Protocol

**2p** NuGet csomag telepítése és program.cs beállítása MCP protokoll kezelésére

`ModelContextProtocol.AspNetCore` csomag; `Program.cs` 11. sor (`AddMcpServer`, `WithHttpTransport`, `WithToolsFromAssembly`) és 35. sor (`MapMcp("/mcp")`).

Az MCP Inspector kapcsolódik a `/mcp` végponthoz, és listázza a 8 függvényt:

![MCP kapcsolat](img/mcp-connected.jpg)
![MCP tools](img/mcp-tools.jpg)

**3p** Teljes SQL tábla adatainak szolgáltatása MCP végponton keresztül (`GetAllTrails` – `HikingTools.cs` 13. sor)

![MCP GetAllTrails](img/mcp-getalltrails.jpg)

**2x2p** SQL tábla egy választható rekordjának szolgáltatása MCP végponton keresztül (`GetTrail` – 30. sor; `GetHut` – 50. sor)

![MCP GetTrail (trailId = 67)](img/mcp-gettrail.jpg)
![MCP GetHut (hutId = 41)](img/mcp-gethut.jpg)

**3p** SQL tábla egy választható rekordjának törlése (`DeleteHut` – 68. sor)

![MCP DeleteHut (hutId = 53)](img/mcp-deletehut.jpg)

**5p** Új rekord felvétele MCP metóduson keresztül SQL táblába (`AddHut` – 82. sor)

![MCP AddHut – paraméterek](img/mcp-addhut-keres.jpg)
![MCP AddHut – eredmény](img/mcp-addhut.jpg)

**2x3p** Rekord módosítása MCP metóduson keresztül SQL táblában (`UpdateTrailDifficulty` – 102. sor; `UpdateHutCapacity` – 119. sor)

![MCP UpdateTrailDifficulty (trailId = 67, difficulty = 3)](img/mcp-updatedifficulty.jpg)
![MCP UpdateHutCapacity (hutId = 53, capacity = 15)](img/mcp-updatecapacity.jpg)

Bónusz (külön pont nélkül): az algoritmus MCP-n keresztül is elérhető.

![MCP GetNearestHut](img/mcp-getnearesthut.jpg)

Részösszeg: 23p
Eddig: 60p

## Weboldal

**1p** A weboldalnak van egy értelmezhető struktúrája (fejléc, szűrhető táblázat, részletek panel, lábléc)

**1p** A weboldal dinamikus tartalommal tölthető fel adatbázison keresztül

**1p** A weboldal használ legalább 20 sor értelmes css-t (`wwwroot/style.css`, 174 sor)

**1p** A weboldal javascriptet használ API végpont által szolgáltatott adatok betöltésére, hozott anyagként (`hozott.js` – `loadTrails`, 6. sor)

**1p** A weboldal javascriptje más funkciót is ellát, mint az adatok betöltése: szűrés és rendezés (`getVisibleTrails`, 26. sor), új ház felvétele (103. sor), törlés megerősítéssel (128. sor)

Táblázat az adatbázisból betöltve:

![Weboldal táblázat](img/web-tablazat.jpg)

Szűrés („Börzsöny”) és egy útvonal részletei a legközelebbi szállással:

![Weboldal részletek](img/web-reszletek.jpg)

Új ház felvétele az űrlappal, majd az eredmény (az új ház lett a legközelebbi, 0 km):

![Weboldal űrlap](img/web-hozzaadas-urlap.jpg)
![Weboldal hozzáadás](img/web-hozzaadas.jpg)

Törlés megerősítés után („Biztosan törlöd: …?”):

![Weboldal törlés](img/web-torles.jpg)

Részösszeg: 5p

**Összesen: 65p**
