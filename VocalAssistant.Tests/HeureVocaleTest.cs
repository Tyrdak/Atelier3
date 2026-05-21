using VocalAssistant;

namespace VocalAssistant.Tests;

[TestClass]
public class HeureVocaleTest
{
    [TestMethod]
    public void Traduire_7h00_RetourneSeptHeuresDuMatin()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 7, 0, 0));

        Assert.AreEqual("sept heures du matin", resultat);
    }
}
