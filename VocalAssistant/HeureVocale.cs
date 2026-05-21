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
        string mot = Chiffres[h];
        string unite = h == 1 ? "heure" : "heures";
        return $"{mot} {unite} du matin";
    }
}
