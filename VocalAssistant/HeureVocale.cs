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
        return $"{MotHeure(dt.Hour)} du matin";
    }

    private static string MotHeure(int h)
    {
        string unite = h == 1 ? "heure" : "heures";
        return $"{Chiffres[h]} {unite}";
    }
}
