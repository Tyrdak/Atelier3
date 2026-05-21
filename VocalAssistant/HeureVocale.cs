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
        if (h >= 13)
        {
            return $"{MotHeure(h - 12)} de l'après-midi";
        }
        return $"{MotHeure(h)} du matin";
    }

    private static string MotHeure(int h)
    {
        string unite = h == 1 ? "heure" : "heures";
        return $"{Chiffres[h]} {unite}";
    }
}
