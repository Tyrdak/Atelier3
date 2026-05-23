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

    public static string Traduire(DateTime dt)
    {
        int h = dt.Hour;
        int m = dt.Minute;
        string? cas = CasSpecial(h);

        if (m == 0)
        {
            return cas ?? $"{MotHeure(HeureSur12(h))} {Periode(h)}";
        }

        if (m == 45)
        {
            int hSuivant = HeureSur12(h) + 1;
            return $"{MotHeure(hSuivant)} moins le quart {Periode(h)}";
        }

        string motMin = MinutesPremiere[m];
        return cas != null
            ? $"{cas} {motMin}"
            : $"{MotHeure(HeureSur12(h))} {motMin} {Periode(h)}";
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
