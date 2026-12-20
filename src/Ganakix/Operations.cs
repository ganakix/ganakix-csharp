// GENERATED from the Ganakix OpenAPI file, openapi.public.v1.json
// (API 0.5.0, spec 800f3d304920136e). Do not edit by hand: it is regenerated when the API changes.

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

    /// <summary>POST /birth-chart, scope charts:read.</summary>
    public Task<JsonElement> BirthChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/birth-chart", null, null, body, requestId, cancellationToken);

    /// <summary>POST /dasha, scope dasha:read.</summary>
    public Task<JsonElement> DashaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/dasha", null, null, body, requestId, cancellationToken);

    /// <summary>POST /divisional-chart, scope charts:read.</summary>
    public Task<JsonElement> DivisionalChartAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/divisional-chart", null, null, body, requestId, cancellationToken);

    /// <summary>Sect, lots, the annual profection and zodiacal releasing at `at` (each technique on request), on the whole-sign chart. POST /hellenistic/reading, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticReadingAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/reading", null, null, body, requestId, cancellationToken);

    /// <summary>The birth's and the partner's whole-sign charts, sect and lots, side by side. POST /hellenistic/relationship, scope hellenistic:read.</summary>
    public Task<JsonElement> HellenisticRelationshipAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/hellenistic/relationship", null, null, body, requestId, cancellationToken);

    /// <summary>POST /houses, scope charts:read.</summary>
    public Task<JsonElement> HousesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/houses", null, null, body, requestId, cancellationToken);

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

    /// <summary>POST /moon-phases, scope panchanga:read.</summary>
    public Task<JsonElement> MoonPhasesAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/moon-phases", null, null, body, requestId, cancellationToken);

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

    /// <summary>Tithi, vara, nakshatra, yoga and karana at one UTC instant. POST /panchanga, scope panchanga:read.</summary>
    public Task<JsonElement> PanchangaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/panchanga", null, null, body, requestId, cancellationToken);

    /// <summary>Sidereal (True Lahiri) ecliptic longitudes at one UTC instant, for the requested bodies or a default nine. POST /planetary-positions, scope charts:read.</summary>
    public Task<JsonElement> PlanetaryPositionsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/planetary-positions", null, null, body, requestId, cancellationToken);

    /// <summary>POST /shadbala, scope strength:read.</summary>
    public Task<JsonElement> ShadbalaAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/shadbala", null, null, body, requestId, cancellationToken);

    /// <summary>The cards of a birth date, by name. POST /tarot/birth-cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotBirthCardsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/birth-cards", null, null, body, requestId, cancellationToken);

    /// <summary>The 78 cards: ids and names. GET /tarot/cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotCardsAsync(object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/cards", null, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>One card: its id and name. GET /tarot/cards/{card_id}, scope tarot:read.</summary>
    public Task<JsonElement> TarotCardsCardIdAsync(string cardId, object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/cards/{card_id}", new Dictionary<string, string> { ["card_id"] = cardId }, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>A spread drawn at random: each position's card id and name, and whether it lies reversed. POST /tarot/draw, scope tarot:read.</summary>
    public Task<JsonElement> TarotDrawAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/tarot/draw", null, null, body, requestId, cancellationToken);

    /// <summary>The spreads: ids, and positions by number and key. GET /tarot/spreads, scope tarot:read.</summary>
    public Task<JsonElement> TarotSpreadsAsync(object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/spreads", null, new Dictionary<string, object?> { ["lang"] = lang }, null, requestId, cancellationToken);

    /// <summary>The week's card for each sign, by name. GET /tarot/week-cards, scope tarot:read.</summary>
    public Task<JsonElement> TarotWeekCardsAsync(object? date = null, object? lang = null, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("GET", "/tarot/week-cards", null, new Dictionary<string, object?> { ["date"] = date, ["lang"] = lang }, null, requestId, cancellationToken);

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

    /// <summary>The planets' signs and motion at the instant. POST /western/sky-now, scope western:read.</summary>
    public Task<JsonElement> WesternSkyNowAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sky-now", null, null, body, requestId, cancellationToken);

    /// <summary>The year from `start`: the eclipses and retrograde periods, placed in the birth chart's houses. POST /western/sky-year, scope western:read.</summary>
    public Task<JsonElement> WesternSkyYearAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/sky-year", null, null, body, requestId, cancellationToken);

    /// <summary>The return chart (Morin) of the Sun to its natal longitude in `year`, compared with the birth chart. POST /western/solar-return, scope western:read.</summary>
    public Task<JsonElement> WesternSolarReturnAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/solar-return", null, null, body, requestId, cancellationToken);

    /// <summary>Each chart's aspects to the other (Leo's aspects and orbs) and each one's bodies in the other's houses. POST /western/synastry, scope western:read.</summary>
    public Task<JsonElement> WesternSynastryAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/synastry", null, null, body, requestId, cancellationToken);

    /// <summary>The transit windows of 1 to 400 days from `start` to `end` across the birth chart. POST /western/transits, scope western:read.</summary>
    public Task<JsonElement> WesternTransitsAsync(object body, string? requestId = null, CancellationToken cancellationToken = default) =>
        CallAsync("POST", "/western/transits", null, null, body, requestId, cancellationToken);
}
