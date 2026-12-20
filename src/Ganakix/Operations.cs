// GENERATED from the Ganakix OpenAPI file, openapi.public.v1.json
// (API 0.6.0, spec fe6c875212091c5b). Do not edit by hand: it is regenerated when the API changes.

#nullable enable
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ganakix;

/// <summary>Every route of the API, one method each.</summary>
public partial class GanakixClient
{
    /// <summary>POST /ascendant, scope charts:read.</summary>
    public Task<JsonElement> AscendantAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ascendant", null, null, body, requestId, cancellationToken);

    /// <summary>POST /ashtakavarga, scope strength:read.</summary>
    public Task<JsonElement> AshtakavargaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ashtakavarga", null, null, body, requestId, cancellationToken);

    /// <summary>POST /ashtakavarga-prastara, scope strength:read.</summary>
    public Task<JsonElement> AshtakavargaPrastaraAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ashtakavarga-prastara", null, null, body, requestId, cancellationToken);

    /// <summary>The year that begins at the Lichun of `lichun_year`, its pillar and the twelve animals' rows; `animal` keeps that animal's row only. POST /bazi/animal-year, scope bazi:read.</summary>
    public Task<JsonElement> BaziAnimalYearAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/animal-year", null, null, body, requestId, cancellationToken);

    /// <summary>The pillars, stems and branches, the day master, element counts, relations and luck pillars, read on the birth's local clock in true solar time. POST /bazi/chart, scope bazi:read.</summary>
    public Task<JsonElement> BaziChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/chart", null, null, body, requestId, cancellationToken);

    /// <summary>The day's pillar, its hours with the noble helper's marked, and tomorrow's day pillar with the chart's pillars it clashes with. POST /bazi/day, scope bazi:read.</summary>
    public Task<JsonElement> BaziDayAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/day", null, null, body, requestId, cancellationToken);

    /// <summary>The lunar New Year that falls in the civil `year`, and each lunar month that holds a day of it: its lunar year's stem and branch, its number, whether it is a leap month, its first day (China Standard Time) and its length in days. POST /bazi/lunar-calendar, scope bazi:read.</summary>
    public Task<JsonElement> BaziLunarCalendarAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/lunar-calendar", null, null, body, requestId, cancellationToken);

    /// <summary>Each side's day master and the relations between the two charts' pillars. POST /bazi/match, scope bazi:read.</summary>
    public Task<JsonElement> BaziMatchAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/match", null, null, body, requestId, cancellationToken);

    /// <summary>The month pillars of the Chinese year that holds `at`, each with its relations to the chart. POST /bazi/months, scope bazi:read.</summary>
    public Task<JsonElement> BaziMonthsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/months", null, null, body, requestId, cancellationToken);

    /// <summary>The year, month, day and hour pillars of the moment `at` (default the moment of the request), with their relations to the chart. POST /bazi/now, scope bazi:read.</summary>
    public Task<JsonElement> BaziNowAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/now", null, null, body, requestId, cancellationToken);

    /// <summary>The 24 terms whose instant falls in the civil `year` on the clock of `timezone`, in time order. POST /bazi/solar-terms, scope bazi:read.</summary>
    public Task<JsonElement> BaziSolarTermsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/solar-terms", null, null, body, requestId, cancellationToken);

    /// <summary>The Chinese year that holds `at` and its pillar's relations to the chart's pillars. POST /bazi/year, scope bazi:read.</summary>
    public Task<JsonElement> BaziYearAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bazi/year", null, null, body, requestId, cancellationToken);

    /// <summary>Each house's strength in virupas and rupas, by its method; `notes` are codes. POST /bhava-bala, scope strength:read.</summary>
    public Task<JsonElement> BhavaBalaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bhava-bala", null, null, body, requestId, cancellationToken);

    /// <summary>The twelve bhavas by Sripati's midpoints, each with its sign and the grahas it holds. POST /bhava-chalit, scope charts:read.</summary>
    public Task<JsonElement> BhavaChalitAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bhava-chalit", null, null, body, requestId, cancellationToken);

    /// <summary>Each house's span, its sign and occupants, and the grahas that sit in another house by the Chalit. POST /bhava-spans, scope charts:read.</summary>
    public Task<JsonElement> BhavaSpansAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/bhava-spans", null, null, body, requestId, cancellationToken);

    /// <summary>POST /birth-chart, scope charts:read.</summary>
    public Task<JsonElement> BirthChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/birth-chart", null, null, body, requestId, cancellationToken);

    /// <summary>The routes of this version with their methods and credit prices. GET /catalog, scope meta:read.</summary>
    public Task<JsonElement> CatalogAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/catalog", null, null, null, requestId, cancellationToken);

    /// <summary>For each sign, its Argala lines and whether a reverse Argala applies; and the Pachakadi roles, by their ids. POST /chart-overlays, scope charts:read.</summary>
    public Task<JsonElement> ChartOverlaysAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/chart-overlays", null, null, body, requestId, cancellationToken);

    /// <summary>The eight kootas of two births, each with its score and the total out of 36, read from both Moons. POST /compatibility, scope compatibility:read.</summary>
    public Task<JsonElement> CompatibilityAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/compatibility", null, null, body, requestId, cancellationToken);

    /// <summary>POST /dasha, scope dasha:read.</summary>
    public Task<JsonElement> DashaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/dasha", null, null, body, requestId, cancellationToken);

    /// <summary>The Mahadashas of the dasha named by `system`, from birth: lord or sign, years, start and end; `applies` is false where the system's own condition is not met. POST /dasha-system, scope dasha:read.</summary>
    public Task<JsonElement> DashaSystemAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/dasha-system", null, null, body, requestId, cancellationToken);

    /// <summary>Each day from `from` for `days` days at the place, read for each birth. POST /day-range, scope panchanga:read.</summary>
    public Task<JsonElement> DayRangeAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/day-range", null, null, body, requestId, cancellationToken);

    /// <summary>Each period of `date` (today without one) at the place, with its start and end on the place's clock. POST /day-timings, scope panchanga:read.</summary>
    public Task<JsonElement> DayTimingsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/day-timings", null, null, body, requestId, cancellationToken);

    /// <summary>The moments in `days` days from `from` when `graha` reaches `degree`, on the reader's clock. POST /degree-search, scope transit:read.</summary>
    public Task<JsonElement> DegreeSearchAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/degree-search", null, null, body, requestId, cancellationToken);

    /// <summary>POST /divisional-chart, scope charts:read.</summary>
    public Task<JsonElement> DivisionalChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/divisional-chart", null, null, body, requestId, cancellationToken);

    /// <summary>The next or previous eclipse, or every eclipse within a window, with its type, its greatest instant and its magnitudes. POST /eclipses, scope panchanga:read.</summary>
    public Task<JsonElement> EclipsesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/eclipses", null, null, body, requestId, cancellationToken);

    /// <summary>Store one rating of a route, with optional text, for the key's account. POST /feedback, scope meta:read.</summary>
    public Task<JsonElement> FeedbackAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/feedback", null, null, body, requestId, cancellationToken);

    /// <summary>The Lagna and the nine grahas in each of the finer vargas, by sign. POST /fine-vargas, scope charts:read.</summary>
    public Task<JsonElement> FineVargasAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/fine-vargas", null, null, body, requestId, cancellationToken);

    /// <summary>The Ghatak table row for the natal Moon sign, and the favourable signs with their lords and days. POST /ghatak-favorable, scope charts:read.</summary>
    public Task<JsonElement> GhatakFavorableAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ghatak-favorable", null, null, body, requestId, cancellationToken);

    /// <summary>Each requested Lot's longitude and sign under the ruleset, reversed by sect where the ruleset says so. POST /hellenistic/lots/calculate, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticLotsCalculateAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/lots/calculate", null, null, body, requestId, cancellationToken);

    /// <summary>The profected sign and its lord, the lord of the year, for the year of life the target instant falls in. POST /hellenistic/profections/annual, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticProfectionsAnnualAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/profections/annual", null, null, body, requestId, cancellationToken);

    /// <summary>One profected sign and lord of the year per year of life, from `start_age` to `end_age`. POST /hellenistic/profections/timeline, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticProfectionsTimelineAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/profections/timeline", null, null, body, requestId, cancellationToken);

    /// <summary>Sect, lots, the annual profection and zodiacal releasing at `at` (each technique on request), on the whole-sign chart. POST /hellenistic/reading, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticReadingAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/reading", null, null, body, requestId, cancellationToken);

    /// <summary>The birth's and the partner's whole-sign charts, sect and lots, side by side. POST /hellenistic/relationship, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticRelationshipAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/relationship", null, null, body, requestId, cancellationToken);

    /// <summary>Each ruleset id the Hellenistic routes take, shipped, reserved or rejected. GET /hellenistic/rulesets, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticRulesetsAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/hellenistic/rulesets", null, null, null, requestId, cancellationToken);

    /// <summary>The chart's sect and the sect light. POST /hellenistic/sect, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticSectAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/sect", null, null, body, requestId, cancellationToken);

    /// <summary>The period at each level, down to `through_level`, that the target instant falls in, released from the Lot asked. POST /hellenistic/zodiacal-releasing/active, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticZodiacalReleasingActiveAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/zodiacal-releasing/active", null, null, body, requestId, cancellationToken);

    /// <summary>The periods down to `through_level` from `start_days` to `end_days` after birth, released from the Lot asked, at most `max_periods` of them. POST /hellenistic/zodiacal-releasing/timeline, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticZodiacalReleasingTimelineAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/zodiacal-releasing/timeline", null, null, body, requestId, cancellationToken);

    /// <summary>The KP horary (prashna) chart for a number from the querent, cast for the moment and place asked. POST /horary, scope kp:read.</summary>
    public Task<JsonElement> HoraryAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/horary", null, null, body, requestId, cancellationToken);

    /// <summary>POST /houses, scope charts:read.</summary>
    public Task<JsonElement> HousesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/houses", null, null, body, requestId, cancellationToken);

    /// <summary>The Indu Lagna's sign and lord, with the Lagna's and the Moon's signs and the ninth signs it is counted from. POST /indu-lagna, scope charts:read.</summary>
    public Task<JsonElement> InduLagnaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/indu-lagna", null, null, body, requestId, cancellationToken);

    /// <summary>The Karakamsha and the twelfth from it, and the graha the Ishta devata is read from, by their ids. POST /ishta-devata, scope jaimini:read.</summary>
    public Task<JsonElement> IshtaDevataAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ishta-devata", null, null, body, requestId, cancellationToken);

    /// <summary>Each graha's Ishta and Kashta phala in virupas, from its exaltation and Chesta rays. POST /ishta-kashta, scope strength:read.</summary>
    public Task<JsonElement> IshtaKashtaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ishta-kashta", null, null, body, requestId, cancellationToken);

    /// <summary>The Varnada Lagna, each graha's pada and the Pranapada; the Pranapada is null when `birth_time_exact` is false. POST /jaimini-points, scope jaimini:read.</summary>
    public Task<JsonElement> JaiminiPointsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/jaimini-points", null, null, body, requestId, cancellationToken);

    /// <summary>`present`, the rule it was read by, the direction, and Rahu's and Ketu's signs. POST /kaal-sarp, scope yoga:read.</summary>
    public Task<JsonElement> KaalSarpAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kaal-sarp", null, null, body, requestId, cancellationToken);

    /// <summary>The chakra's places and the grahas in each on `date`, against the birth chart. POST /kalanala, scope charts:read.</summary>
    public Task<JsonElement> KalanalaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kalanala", null, null, body, requestId, cancellationToken);

    /// <summary>The Krishnamurti Paddhati chart of a birth: the cusps and planets with their star and sub lords. POST /kp, scope kp:read.</summary>
    public Task<JsonElement> KpAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp", null, null, body, requestId, cancellationToken);

    /// <summary>The KP Vimshottari periods of a birth, from the Moon's position in the KP frame. POST /kp-dasha, scope kp:read.</summary>
    public Task<JsonElement> KpDashaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp-dasha", null, null, body, requestId, cancellationToken);

    /// <summary>The ruling planets at the moment (now without one), by their ids. POST /kp-moment, scope kp:read.</summary>
    public Task<JsonElement> KpMomentAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp-moment", null, null, body, requestId, cancellationToken);

    /// <summary>The houses Rahu and Ketu signify by KP rules: their own placement, their star lord, their sign lord and the planets they conjoin or are aspected by. POST /kp-node-signification, scope kp:read.</summary>
    public Task<JsonElement> KpNodeSignificationAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp-node-signification", null, null, body, requestId, cancellationToken);

    /// <summary>For each sidereal longitude, its sign lord, star lord, sub lord and sub-sub lord. POST /kp-position, scope kp:read.</summary>
    public Task<JsonElement> KpPositionAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp-position", null, null, body, requestId, cancellationToken);

    /// <summary>Each requested body's sidereal longitude at one instant with its KP sign, star, sub and sub-sub lords. POST /kp-transit, scope kp:read.</summary>
    public Task<JsonElement> KpTransitAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/kp-transit", null, null, body, requestId, cancellationToken);

    /// <summary>The Lal Kitab chart (houses and planets). POST /lalkitab/chart, scope lalkitab:read.</summary>
    public Task<JsonElement> LalkitabChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/lalkitab/chart", null, null, body, requestId, cancellationToken);

    /// <summary>A Lal Kitab chart from each of the nine planets placed by house. POST /lalkitab/chart-by-houses, scope lalkitab:read.</summary>
    public Task<JsonElement> LalkitabChartByHousesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/lalkitab/chart-by-houses", null, null, body, requestId, cancellationToken);

    /// <summary>The Lal Kitab year chart (varshphal) for the year of life running on `at` (35-year cycle; Saturn at year 1). POST /lalkitab/varshphal, scope lalkitab:read.</summary>
    public Task<JsonElement> LalkitabVarshphalAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/lalkitab/varshphal", null, null, body, requestId, cancellationToken);

    /// <summary>Place suggestions as the user types, proxied to the private Location service. GET /location/autocomplete, scope location:read.</summary>
    public Task<JsonElement> LocationAutocompleteAsync(object q, object? limit = null, object? country = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/location/autocomplete", null, new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["country"] = country }, null, requestId, cancellationToken);

    /// <summary>The place an earlier answer's `id` names (`geonames:&lt;digits&gt;`, or the bare digits), proxied to the private Location service. GET /location/places, scope location:read.</summary>
    public Task<JsonElement> LocationPlacesAsync(object placeId, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/location/places", null, new Dictionary<string, object?> { ["place_id"] = placeId }, null, requestId, cancellationToken);

    /// <summary>Coordinate to the nearest settlements, proxied to the private Location service; `distanceMeters` is to each settlement's centre, not to a street address. GET /location/reverse, scope location:read.</summary>
    public Task<JsonElement> LocationReverseAsync(object latitude, object longitude, object? limit = null, object? radiusM = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/location/reverse", null, new Dictionary<string, object?> { ["latitude"] = latitude, ["longitude"] = longitude, ["limit"] = limit, ["radius_m"] = radiusM }, null, requestId, cancellationToken);

    /// <summary>Forward place search, proxied to the private Location service. GET /location/search, scope location:read.</summary>
    public Task<JsonElement> LocationSearchAsync(object q, object? limit = null, object? country = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/location/search", null, new Dictionary<string, object?> { ["q"] = q, ["limit"] = limit, ["country"] = country }, null, requestId, cancellationToken);

    /// <summary>Coordinate to IANA zone, proxied to the private Location service. GET /location/timezone, scope location:read.</summary>
    public Task<JsonElement> LocationTimezoneAsync(object latitude, object longitude, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/location/timezone", null, new Dictionary<string, object?> { ["latitude"] = latitude, ["longitude"] = longitude }, null, requestId, cancellationToken);

    /// <summary>Each pair of grahas' relation, by their ids. POST /maitri-table, scope charts:read.</summary>
    public Task<JsonElement> MaitriTableAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/maitri-table", null, null, body, requestId, cancellationToken);

    /// <summary>Whether Mars forms Mangal dosha in one chart, and the cancellation rules the chosen profile applies. POST /manglik, scope compatibility:read.</summary>
    public Task<JsonElement> ManglikAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/manglik", null, null, body, requestId, cancellationToken);

    /// <summary>POST /moon-phases, scope panchanga:read.</summary>
    public Task<JsonElement> MoonPhasesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/moon-phases", null, null, body, requestId, cancellationToken);

    /// <summary>The Koota facts that two Moon signs alone give. POST /moon-sign-matching, scope compatibility:read.</summary>
    public Task<JsonElement> MoonSignMatchingAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/moon-sign-matching", null, null, body, requestId, cancellationToken);

    /// <summary>Rahu kalam, yamaganda, gulika kalam, abhijit, brahma, vijaya and nishita kala for the civil day of the instant at the place. POST /muhurta, scope muhurta:read.</summary>
    public Task<JsonElement> MuhurtaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/muhurta", null, null, body, requestId, cancellationToken);

    /// <summary>The dates in the next `days` days on which `act` is classically allowed at the place. POST /muhurta-act-dates, scope muhurta:read.</summary>
    public Task<JsonElement> MuhurtaActDatesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/muhurta-act-dates", null, null, body, requestId, cancellationToken);

    /// <summary>The dates and windows for `activity` from `from`, checked against the people the occasion names (bride and groom, householder, traveller or child). POST /muhurta-dates, scope muhurta:read.</summary>
    public Task<JsonElement> MuhurtaDatesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/muhurta-dates", null, null, body, requestId, cancellationToken);

    /// <summary>Each occurrence of the named muhurta from the instant onward, within the window, at the place. POST /muhurta-search, scope muhurta:read.</summary>
    public Task<JsonElement> MuhurtaSearchAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/muhurta-search", null, null, body, requestId, cancellationToken);

    /// <summary>The chart's grahas by nakshatra, by their ids. POST /nakshatra-matrix, scope charts:read.</summary>
    public Task<JsonElement> NakshatraMatrixAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/nakshatra-matrix", null, null, body, requestId, cancellationToken);

    /// <summary>The Koota facts that the nakshatra padas of two names' first sounds give. POST /name-matching, scope compatibility:read.</summary>
    public Task<JsonElement> NameMatchingAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/name-matching", null, null, body, requestId, cancellationToken);

    /// <summary>Exactly one of: the one sound it opens with, the sounds the table leaves open, or none. POST /name-read, scope compatibility:read.</summary>
    public Task<JsonElement> NameReadAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/name-read", null, null, body, requestId, cancellationToken);

    /// <summary>The name sounds of the avakahada table, each with its nakshatra pada and sign. POST /name-sounds, scope compatibility:read.</summary>
    public Task<JsonElement> NameSoundsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/name-sounds", null, null, body, requestId, cancellationToken);

    /// <summary>The nine taras counted from the Moon's nakshatra, with the nakshatras in each, by their ids. POST /navatara, scope charts:read.</summary>
    public Task<JsonElement> NavataraAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/navatara", null, null, body, requestId, cancellationToken);

    /// <summary>From `from` (today without one): the coming phases and the next eclipse visible at the place. POST /next-sky-events, scope panchanga:read.</summary>
    public Task<JsonElement> NextSkyEventsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/next-sky-events", null, null, body, requestId, cancellationToken);

    /// <summary>Numerology compatibility facts of two people. POST /numerology/compatibility, scope numerology:read.</summary>
    public Task<JsonElement> NumerologyCompatibilityAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/compatibility", null, null, body, requestId, cancellationToken);

    /// <summary>Core numbers (Chaldean by default, or Pythagorean). POST /numerology/core, scope numerology:read.</summary>
    public Task<JsonElement> NumerologyCoreAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/core", null, null, body, requestId, cancellationToken);

    /// <summary>Personal year, month and day cycles. POST /numerology/cycles, scope numerology:read.</summary>
    public Task<JsonElement> NumerologyCyclesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/cycles", null, null, body, requestId, cancellationToken);

    /// <summary>The number of a mobile, vehicle or house number. POST /numerology/everyday, scope numerology:read.</summary>
    public Task<JsonElement> NumerologyEverydayAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/everyday", null, null, body, requestId, cancellationToken);

    /// <summary>Numbers of other spellings of a name. POST /numerology/spellings, scope numerology:read.</summary>
    public Task<JsonElement> NumerologySpellingsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/spellings", null, null, body, requestId, cancellationToken);

    /// <summary>One further topic's numbers, by id: birth_chart (Chaldean); life_stages, essence, name_in_depth or karmic_numbers (Pythagorean). POST /numerology/topic, scope numerology:read.</summary>
    public Task<JsonElement> NumerologyTopicAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/numerology/topic", null, null, body, requestId, cancellationToken);

    /// <summary>Each check's convention, whether it is present and, for the Pitra dosha, its level. POST /other-afflictions, scope yoga:read.</summary>
    public Task<JsonElement> OtherAfflictionsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/other-afflictions", null, null, body, requestId, cancellationToken);

    /// <summary>Tithi, vara, nakshatra, yoga and karana at one UTC instant. POST /panchanga, scope panchanga:read.</summary>
    public Task<JsonElement> PanchangaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/panchanga", null, null, body, requestId, cancellationToken);

    /// <summary>The current tithi, vara, nakshatra, yoga and karana at the instant, and each change of them within the window, at the place. POST /panchanga-transitions, scope panchanga:read.</summary>
    public Task<JsonElement> PanchangaTransitionsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/panchanga-transitions", null, null, body, requestId, cancellationToken);

    /// <summary>The sign ingresses, retrograde and direct stations and conjunctions of one body within the window after the instant. POST /planetary-events, scope transit:read.</summary>
    public Task<JsonElement> PlanetaryEventsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/planetary-events", null, null, body, requestId, cancellationToken);

    /// <summary>Sidereal (True Lahiri) ecliptic longitudes at one UTC instant, for the requested bodies or a default nine. POST /planetary-positions, scope charts:read.</summary>
    public Task<JsonElement> PlanetaryPositionsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/planetary-positions", null, null, body, requestId, cancellationToken);

    /// <summary>The chart cast at `asked_at` at the place, and for the question's kind each verse's conditions, formed or not; never added up into a verdict. POST /prashna, scope charts:read.</summary>
    public Task<JsonElement> PrashnaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/prashna", null, null, body, requestId, cancellationToken);

    /// <summary>The day in each regional calendar at the moment (now without one). POST /regional-calendars, scope panchanga:read.</summary>
    public Task<JsonElement> RegionalCalendarsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/regional-calendars", null, null, body, requestId, cancellationToken);

    /// <summary>The next occurrence of each requested event kind after the instant, at the place, within the search window; an event that does not occur in the window says why. POST /rise-set, scope panchanga:read.</summary>
    public Task<JsonElement> RiseSetAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/rise-set", null, null, body, requestId, cancellationToken);

    /// <summary>Whether Saturn, at the instant asked, is in sade sati from the natal Moon: the phase, the natal Moon sign and Saturn's house from the Moon. POST /sade-sati, scope transit:read.</summary>
    public Task<JsonElement> SadeSatiAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/sade-sati", null, null, body, requestId, cancellationToken);

    /// <summary>The Sarvatobhadra chakra rulesets. GET /sarvatobhadra/rulesets, scope sarvatobhadra:read.</summary>
    public Task<JsonElement> SarvatobhadraRulesetsAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/sarvatobhadra/rulesets", null, null, null, requestId, cancellationToken);

    /// <summary>Saturn's house from the natal Moon at the instant asked, and whether that is ashtama, kantaka or ardhashtama shani. POST /saturn-transits, scope transit:read.</summary>
    public Task<JsonElement> SaturnTransitsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/saturn-transits", null, null, body, requestId, cancellationToken);

    /// <summary>POST /shadbala, scope strength:read.</summary>
    public Task<JsonElement> ShadbalaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/shadbala", null, null, body, requestId, cancellationToken);

    /// <summary>The Sun's sidereal sign as the solar month, the sankrantis within the window, the ayana and the ritu. POST /solar-calendar, scope panchanga:read.</summary>
    public Task<JsonElement> SolarCalendarAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/solar-calendar", null, null, body, requestId, cancellationToken);

    /// <summary>The calling key's prefix, plan, daily and monthly quotas, per-minute rate and burst. GET /status, scope meta:read.</summary>
    public Task<JsonElement> StatusAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/status", null, null, null, requestId, cancellationToken);

    /// <summary>The running Tajika month and day: each with its starts and ends on the birthplace's clock. POST /tajika-month-day, scope charts:read.</summary>
    public Task<JsonElement> TajikaMonthDayAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tajika-month-day", null, null, body, requestId, cancellationToken);

    /// <summary>The cards of a birth date, by name. POST /tarot/birth-cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotBirthCardsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/birth-cards", null, null, body, requestId, cancellationToken);

    /// <summary>The 78 cards: ids and names. GET /tarot/cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotCardsAsync(object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/cards", null, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>One card: its id and name. GET /tarot/cards/{card_id}, scope tarot:read.</summary>
    public Task<JsonElement> TarotCardsCardIdAsync(string cardId, object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/cards/{card_id}", new Dictionary<string, string> { ["card_id"] = cardId }, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>One card for a date (today, UTC, when none is sent), fixed by the date and, when sent, the developer's seed: the same date and seed give the same card to anyone. POST /tarot/daily, scope tarot:read.</summary>
    public Task<JsonElement> TarotDailyAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/daily", null, null, body, requestId, cancellationToken);

    /// <summary>A spread drawn at random: each position's card id and name, and whether it lies reversed. POST /tarot/draw, scope tarot:read.</summary>
    public Task<JsonElement> TarotDrawAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/draw", null, null, body, requestId, cancellationToken);

    /// <summary>count cards dealt from the 78 in order, each with whether it lies reversed. POST /tarot/shuffle, scope tarot:read.</summary>
    public Task<JsonElement> TarotShuffleAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/shuffle", null, null, body, requestId, cancellationToken);

    /// <summary>The spreads: ids, and positions by number and key. GET /tarot/spreads, scope tarot:read.</summary>
    public Task<JsonElement> TarotSpreadsAsync(object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/spreads", null, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>The week's card for each sign, by name. GET /tarot/week-cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotWeekCardsAsync(object? date = null, object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/week-cards", null, new Dictionary<string, object?> { ["date"] = date, ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>Each of the ten Poruthams for the bride and the groom, from their Moon nakshatras. POST /ten-poruthams, scope compatibility:read.</summary>
    public Task<JsonElement> TenPoruthamsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/ten-poruthams", null, null, body, requestId, cancellationToken);

    /// <summary>The day the thousandth Moon since birth is reached, on the place's clock. POST /thousand-moons, scope panchanga:read.</summary>
    public Task<JsonElement> ThousandMoonsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/thousand-moons", null, null, body, requestId, cancellationToken);

    /// <summary>The moment the Sun and Moon return to the birth tithi in `target_year` (the year running now without one), and its chart. POST /tithi-pravesha, scope charts:read.</summary>
    public Task<JsonElement> TithiPraveshaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tithi-pravesha", null, null, body, requestId, cancellationToken);

    /// <summary>The transiting planets at one instant, each with the house it occupies counted from the natal reference (the Moon by default) and its vedha. POST /transit, scope transit:read.</summary>
    public Task<JsonElement> TransitAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/transit", null, null, body, requestId, cancellationToken);

    /// <summary>Each change from `start` for `days` days, on the reader's clock, against the birth chart. POST /transit-calendar, scope transit:read.</summary>
    public Task<JsonElement> TransitCalendarAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/transit-calendar", null, null, body, requestId, cancellationToken);

    /// <summary>The events of one planet's transit within a window, each with the sign entered, its house from the natal reference and the vedha that obstructs it. POST /transit-events, scope transit:read.</summary>
    public Task<JsonElement> TransitEventsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/transit-events", null, null, body, requestId, cancellationToken);

    /// <summary>Gulika's and Mandi's longitudes and signs, and whether the birth is by day. POST /upagraha, scope charts:read.</summary>
    public Task<JsonElement> UpagrahaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/upagraha", null, null, body, requestId, cancellationToken);

    /// <summary>The solar return of `target_year` (the year running now without one): its chart, Muntha and year lord; `matter_house` asks one life area. POST /varshaphala, scope charts:read.</summary>
    public Task<JsonElement> VarshaphalaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/varshaphala", null, null, body, requestId, cancellationToken);

    /// <summary>The Vastu marma rulesets. GET /vastu/marma/rulesets, scope vastu:read.</summary>
    public Task<JsonElement> VastuMarmaRulesetsAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/vastu/marma/rulesets", null, null, null, requestId, cancellationToken);

    /// <summary>The Vastu rulesets. GET /vastu/rulesets, scope vastu:read.</summary>
    public Task<JsonElement> VastuRulesetsAsync(string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/vastu/rulesets", null, null, null, requestId, cancellationToken);

    /// <summary>Each graha's strength out of 20 in each scheme; `notes` are codes. POST /vimsopaka, scope strength:read.</summary>
    public Task<JsonElement> VimsopakaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/vimsopaka", null, null, body, requestId, cancellationToken);

    /// <summary>The six special nakshatras from the birth star with the grahas in each at noon on `date`, and the birth grahas in a pushkara degree. POST /vital-stars, scope charts:read.</summary>
    public Task<JsonElement> VitalStarsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/vital-stars", null, null, body, requestId, cancellationToken);

    /// <summary>The midpoint composite chart (Townley) and its aspects. POST /western/composite, scope western:read.</summary>
    public Task<JsonElement> WesternCompositeAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/composite", null, null, body, requestId, cancellationToken);

    /// <summary>The chart of the midpoint in time and place (Davison) and its aspects. POST /western/davison, scope western:read.</summary>
    public Task<JsonElement> WesternDavisonAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/davison", null, null, body, requestId, cancellationToken);

    /// <summary>The Moon, Sun, Mercury, Venus and Mars across the birth chart on one local date. POST /western/day, scope western:read.</summary>
    public Task<JsonElement> WesternDayAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/day", null, null, body, requestId, cancellationToken);

    /// <summary>The windows in `days` days from `start` that the electional rules mark for the matter. POST /western/good-days, scope western:read.</summary>
    public Task<JsonElement> WesternGoodDaysAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/good-days", null, null, body, requestId, cancellationToken);

    /// <summary>The horary chart for the moment and place, with the significators of the topic. POST /western/horary, scope western:read.</summary>
    public Task<JsonElement> WesternHoraryAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/horary", null, null, body, requestId, cancellationToken);

    /// <summary>The return chart of the Moon to its natal longitude after `from`, compared with the birth chart. POST /western/lunar-return, scope western:read.</summary>
    public Task<JsonElement> WesternLunarReturnAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/lunar-return", null, null, body, requestId, cancellationToken);

    /// <summary>The Moon's phase, sign, void-of-course and next phases at the instant. POST /western/moon, scope western:read.</summary>
    public Task<JsonElement> WesternMoonAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/moon", null, null, body, requestId, cancellationToken);

    /// <summary>Planets, houses, angles, aspects, dignities and patterns of the birth chart, in the modern or the traditional layer. POST /western/natal, scope western:read.</summary>
    public Task<JsonElement> WesternNatalAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/natal", null, null, body, requestId, cancellationToken);

    /// <summary>The windows of the span that starts at `start`, across the birth chart. POST /western/periods, scope western:read.</summary>
    public Task<JsonElement> WesternPeriodsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/periods", null, null, body, requestId, cancellationToken);

    /// <summary>The secondary progressed chart (Leo) for `target_date` and its aspects to the birth chart. POST /western/progressed, scope western:read.</summary>
    public Task<JsonElement> WesternProgressedAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/progressed", null, null, body, requestId, cancellationToken);

    /// <summary>The birth chart, or a solar or lunar return, in the sidereal zodiac (Fagan-Bradley); `chart` picks `natal` (the default), `solar_return` (with `year`) or `lunar_return` (with `from` and `from_timezone`). POST /western/sidereal, scope western:read.</summary>
    public Task<JsonElement> WesternSiderealAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sidereal", null, null, body, requestId, cancellationToken);

    /// <summary>Each sign's element, modality and traditional ruler, and the angle between the two signs (the same sign, sextile, square, trine, opposition or disjunct), in the tropical zodiac. POST /western/sign-pair, scope western:read.</summary>
    public Task<JsonElement> WesternSignPairAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sign-pair", null, null, body, requestId, cancellationToken);

    /// <summary>The planets' signs and motion at the instant. POST /western/sky-now, scope western:read.</summary>
    public Task<JsonElement> WesternSkyNowAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sky-now", null, null, body, requestId, cancellationToken);

    /// <summary>The year from `start`: the eclipses and retrograde periods, placed in the birth chart's houses. POST /western/sky-year, scope western:read.</summary>
    public Task<JsonElement> WesternSkyYearAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sky-year", null, null, body, requestId, cancellationToken);

    /// <summary>The return chart (Morin) of the Sun to its natal longitude in `year`, compared with the birth chart. POST /western/solar-return, scope western:read.</summary>
    public Task<JsonElement> WesternSolarReturnAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/solar-return", null, null, body, requestId, cancellationToken);

    /// <summary>The tropical sign the Sun stands in at `datetime_utc`, with the sign's element, modality and traditional ruler, the Sun's longitude, and the exact UTC instants of the Sun's ingress into this sign and into the next one (for a birth on a cusp day). POST /western/sun-sign, scope western:read.</summary>
    public Task<JsonElement> WesternSunSignAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sun-sign", null, null, body, requestId, cancellationToken);

    /// <summary>Each chart's aspects to the other (Leo's aspects and orbs) and each one's bodies in the other's houses. POST /western/synastry, scope western:read.</summary>
    public Task<JsonElement> WesternSynastryAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/synastry", null, null, body, requestId, cancellationToken);

    /// <summary>The transit windows of 1 to 400 days from `start` to `end` across the birth chart. POST /western/transits, scope western:read.</summary>
    public Task<JsonElement> WesternTransitsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/transits", null, null, body, requestId, cancellationToken);

    /// <summary>The yogas the engine evaluates for a birth chart. POST /yogas, scope yoga:read.</summary>
    public Task<JsonElement> YogasAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/yogas", null, null, body, requestId, cancellationToken);

    /// <summary>The eight Yoginis' Mahadashas from birth: Yogini, lord, years, start and end, and the balance at birth. POST /yogini-dasha, scope dasha:read.</summary>
    public Task<JsonElement> YoginiDashaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/yogini-dasha", null, null, body, requestId, cancellationToken);
}
