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
        if (h == 12) return "midi";
        if (h == 0) return "minuit";
        int heureAffichee = h >= 13 ? h - 12 : h;
        return $"{MotHeure(heureAffichee)} {Periode(h)}";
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
