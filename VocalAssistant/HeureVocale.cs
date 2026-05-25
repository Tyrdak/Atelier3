namespace VocalAssistant;

public static class HeureVocale
{
    private static readonly string[] Chiffres =
    {
        "zero", "une", "deux", "trois", "quatre", "cinq",
        "six", "sept", "huit", "neuf", "dix", "onze"
    };

    private static readonly Dictionary<int, string> MinutesPremiere = new()
    {
        { 5,  "cinq" },
        { 10, "dix" },
        { 15, "et quart" },
        { 20, "vingt" },
        { 25, "vingt-cinq" },
    };

    private static readonly Dictionary<int, string> MinutesDeuxieme = new()
    {
        { 35, "moins vingt-cinq" },
        { 40, "moins vingt" },
        { 45, "moins le quart" },
        { 50, "moins dix" },
        { 55, "moins cinq" },
    };

    public static string Traduire(DateTime dt)
    {
        int h = dt.Hour;
        int m = dt.Minute;

        int reste = m % 5;
        if (reste != 0)
        {
            return AvecApproximation(dt, reste);
        }

        string? cas = CasSpecial(h);

        if (m == 0)
        {
            return cas ?? HeureAvecPeriode(h);
        }

        if (m > 30)
        {
            int hSuivant24 = (h + 1) % 24;
            string motMin2 = MinutesDeuxieme[m];
            string? casSuivant = CasSpecial(hSuivant24);
            return casSuivant != null
                ? $"{casSuivant} {motMin2}"
                : HeureAvecPeriode(hSuivant24, motMin2);
        }

        string motMin = MinutesPremiere[m];
        return cas != null
            ? $"{cas} {motMin}"
            : HeureAvecPeriode(h, motMin);
    }

    private static string HeureAvecPeriode(int h, string? milieu = null)
    {
        string mid = milieu == null ? "" : $" {milieu}";
        return $"{MotHeure(HeureSur12(h))}{mid} {Periode(h)}";
    }

    private static string AvecApproximation(DateTime dt, int reste)
    {
        int delta = reste <= 2 ? -reste : 5 - reste;
        int ecart = Math.Abs(delta);
        string baseStr = Traduire(dt.AddMinutes(delta));
        string mot = ecart == 1 ? "une minute" : $"{Chiffres[ecart]} minutes";
        return $"{baseStr} à {mot} près";
    }

    private static string? CasSpecial(int h)
    {
        return h switch
        {
            12 => "midi",
            0 => "minuit",
            _ => null
        };
    }

    private static int HeureSur12(int h)
    {
        return h >= 13 ? h - 12 : h;
    }

    private static string MotHeure(int h)
    {
        string unite = h == 1 ? "heure" : "heures";
        return $"{Chiffres[h]} {unite}";
    }

    private static string Periode(int h)
    {
        return h >= 13 ? "de l'après-midi" : "du matin";
    }
}
