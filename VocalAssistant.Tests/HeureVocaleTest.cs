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

    [TestMethod]
    public void Traduire_1h00_RetourneUneHeureDuMatin()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 1, 0, 0));

        Assert.AreEqual("une heure du matin", resultat);
    }

    [TestMethod]
    public void Traduire_14h00_RetourneDeuxHeuresDeLApresMidi()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 14, 0, 0));

        Assert.AreEqual("deux heures de l'après-midi", resultat);
    }

    [TestMethod]
    public void Traduire_12h00_RetourneMidi()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 12, 0, 0));

        Assert.AreEqual("midi", resultat);
    }

    [TestMethod]
    public void Traduire_00h00_RetourneMinuit()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 0, 0, 0));

        Assert.AreEqual("minuit", resultat);
    }

    [TestMethod]
    public void Traduire_12h10_RetourneMidiDix()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 12, 10, 0));

        Assert.AreEqual("midi dix", resultat);
    }

    [TestMethod]
    public void Traduire_15h25_RetourneTroisHeuresVingtCinqApresMidi()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 15, 25, 0));

        Assert.AreEqual("trois heures vingt-cinq de l'après-midi", resultat);
    }

    [TestMethod]
    public void Traduire_00h15_RetourneMinuitEtQuart()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 0, 15, 0));

        Assert.AreEqual("minuit et quart", resultat);
    }

    [TestMethod]
    public void Traduire_8h45_RetourneNeufHeuresMoinsLeQuartDuMatin()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 8, 45, 0));

        Assert.AreEqual("neuf heures moins le quart du matin", resultat);
    }

    [TestMethod]
    public void Traduire_12h35_RetourneUneHeureMoinsVingtCinqDeLApresMidi()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 12, 35, 0));

        Assert.AreEqual("une heure moins vingt-cinq de l'après-midi", resultat);
    }

    [TestMethod]
    public void Traduire_11h45_RetourneMidiMoinsLeQuart()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 11, 45, 0));

        Assert.AreEqual("midi moins le quart", resultat);
    }

    [TestMethod]
    public void Traduire_12h04_RetourneMidiCinqAUneMinutePres()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 12, 4, 0));

        Assert.AreEqual("midi cinq à une minute près", resultat);
    }

    [TestMethod]
    public void Traduire_8h48_RetourneNeufHeuresMoinsDixDuMatinADeuxMinutesPres()
    {
        var resultat = HeureVocale.Traduire(new DateTime(2026, 1, 1, 8, 48, 0));

        Assert.AreEqual("neuf heures moins dix du matin à deux minutes près", resultat);
    }
}
