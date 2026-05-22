namespace VocalAssistant;

public static class HeureVocale
{
    private static readonly string[] Chiffres =
    {
        "zero", "une", "deux", "trois", "quatre", "cinq",
        "six", "sept", "huit", "neuf", "dix", "onze"
    };

    public static string Traduire(DateTime dt)
    {
        int h = dt.Hour;
        return CasSpecial(h) ?? $"{MotHeure(HeureSur12(h))} {Periode(h)}";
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
