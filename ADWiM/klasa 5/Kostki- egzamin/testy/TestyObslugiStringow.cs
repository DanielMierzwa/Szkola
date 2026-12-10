using System;
using System.Collections.Generic;
using System.Text;
using konsolowa;

namespace testy
{
    [TestClass]
    public sealed class TestyObslugiStringow
    {
        [TestMethod]
        public void TestCzyLiczenieSamoglosekDziala()
        {
            string przykladowyTekst = "Przykład tekstu";
            Assert.AreEqual(4,ObslugaStringow.PoliczSamogloski(przykladowyTekst));
        }

        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        public void TestCzyLiczenieSamoglosekZwracaZeroPrzyNullAlboPustyString(string tekst)
        {
            Assert.AreEqual(0, ObslugaStringow.PoliczSamogloski(tekst));
        }
        [TestMethod]
        [DataRow("Przykład  tekstu", "Przykład tekstu")]
        [DataRow("Abba;;;to zespół", "Aba;to zespół")]
        public void TestCzyUsuwaniePowtorzenDziala(string tekstZPowtorzeniami, string tekstBezPowtorzen)
        {
            Assert.AreEqual(tekstBezPowtorzen, ObslugaStringow.UsunPowtorzenia(tekstZPowtorzeniami));
        }
    }
}
