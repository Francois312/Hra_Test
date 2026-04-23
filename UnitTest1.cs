using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Hra;
using static Hra.Dobrodruh;

namespace HraTest
{

    [TestClass]
    public class UnitTest1
    {
        ClenCechu clenCechu = new ClenCechu("Kaja");
        Dobrodruh dobrodruh = new Dobrodruh("Olaf", "Válečník", Dobrodruh.Zbran.Mec, Dobrodruh.Brneni.Kozene);
        Obchodnik obchodnik = new Obchodnik("Bebe", Obchodnik.TypObchodu.Jidlo);

        [TestMethod]
        public void TestJmeno_Validni()
        {
            ClenCechu c = new ClenCechu("Pepa");
            Assert.AreEqual("Pepa", c.Jmeno);
        }

        [TestMethod]
        public void TestJmeno_Prazdne()
        {
            ClenCechu c = new ClenCechu("");
            Assert.IsNull(c.Jmeno);
        }

        [TestMethod]
        public void TestJmeno_Mezery()
        {
            ClenCechu c = new ClenCechu("   ");
            Assert.IsNull(c.Jmeno);
        }

        [TestMethod]
        public void TestJmeno_Dlouhe()
        {
            ClenCechu c = new ClenCechu("1234567890123");
            Assert.IsNull(c.Jmeno);
        }
        /************************************************************/

        [TestMethod]
        public void TestZdravi_Vychozi()
        {
            Assert.AreEqual(100, clenCechu.Zdravi);
        }

        [TestMethod]
        public void TestEnergie_Vychozi()
        {
            Assert.AreEqual(50, clenCechu.Energie);
        }

        [TestMethod]
        public void TestUroven_Vychozi()
        {
            Assert.AreEqual(1, clenCechu.Uroven);
        }

        [TestMethod]
        public void TestJeAktivni_Vychozi()
        {
            Assert.AreEqual(true, clenCechu.JeAktivni);
        }


        [TestMethod]
        public void TestTrenuj()
        {
            // pokud je zadaná hodnota záporná nebo 0, nic se nestane. 
            clenCechu.Trenuj(-500);
            Assert.AreEqual(50, clenCechu.energie);

            clenCechu.Trenuj(0);
            Assert.AreEqual(50, clenCechu.energie);

            clenCechu.Trenuj(30);

            // Je energie 80?
            Assert.AreEqual(clenCechu.energie, 80);

            // Je energie max 100?
            clenCechu.Trenuj(500);
            Assert.AreEqual(clenCechu.energie, 100);
        }

        [TestMethod]
        public void TestUtrzZraneni()
        {

            // pokud je zadaná hodnota záporná nebo 0, nic se nestane. 
            clenCechu.UtrzZraneni(-500);
            Assert.AreEqual(100, clenCechu.zdravi);

            clenCechu.UtrzZraneni(0);
            Assert.AreEqual(100, clenCechu.zdravi);

            // Utrzel poskozeni??????? :O :OOO
            clenCechu.UtrzZraneni(50);
            Assert.AreEqual(clenCechu.zdravi, 50);

            // Nesmi klesnout pod nulu
            clenCechu.UtrzZraneni(200);
            Assert.AreEqual(clenCechu.zdravi, 0);

            // pokud zdraví klesne na 0, vlastnost JeAktivni se nastaví na false
            clenCechu.UtrzZraneni(100);
            Assert.AreEqual(clenCechu.jeAktivni, false);
        }
        /***********************************************************************************/
        [TestMethod]
        public void TestOdpocivej()
        {
            clenCechu.UtrzZraneni(20);
            clenCechu.Odpocivej();
            Assert.AreEqual(90, clenCechu.zdravi);
            Assert.AreEqual(55, clenCechu.energie);

            clenCechu.energie = 100;
            clenCechu.zdravi = 100;
            clenCechu.Odpocivej();
            Assert.AreEqual(100, clenCechu.zdravi);
            Assert.AreEqual(100, clenCechu.energie);
        }
        /***********************************************************************************/

        [TestMethod]
        public void TestPovolani_Validni()
        {
            Assert.AreEqual("Válečník", dobrodruh.Povolani);
        }

        [TestMethod]
        public void TestPovolani_Nevalidni()
        {
            Dobrodruh d = new Dobrodruh("Test", "Kuchar", Zbran.Mec, Brneni.Kozene);
            Assert.IsNull(d.Povolani);
        }

        [TestMethod]
        public void TestZkusenosti_Vychozi()
        {
            Assert.AreEqual(0, dobrodruh.Zkusenosti);
        }

        [TestMethod]
        public void TestPridejZkusenosti()
        {
            dobrodruh.PridejZkusenosti(20);
            Assert.AreEqual(20, dobrodruh.Zkusenosti);
            dobrodruh.PridejZkusenosti(90);
            Assert.AreEqual(2, clenCechu.uroven);
            Assert.AreEqual(110, dobrodruh.Zkusenosti);
        }

        [TestMethod]
        public void TestPouzijSchopnost()
        {
            dobrodruh.PouzijSchopnost();
            Assert.AreEqual(40, clenCechu.energie);
            Assert.AreEqual(true, dobrodruh.PouzijSchopnost());
            dobrodruh.PouzijSchopnost();
            dobrodruh.PouzijSchopnost();
            dobrodruh.PouzijSchopnost();
            dobrodruh.PouzijSchopnost();
            Assert.AreEqual(0, clenCechu.energie);
            Assert.AreEqual(false, dobrodruh.PouzijSchopnost());
        }

        [TestMethod]
        public void TestPocetPredmetu_Vychozi()
        {
            Assert.AreEqual(10, obchodnik.PocetPredmetu);
        }

        [TestMethod]
        public void TestProdej()
        { 
            obchodnik.Prodej(-5);
            Assert.AreEqual(10, obchodnik.PocetPredmetu);

            obchodnik.Prodej(0);
            Assert.AreEqual(10, obchodnik.PocetPredmetu);

            // Prodal 
            obchodnik.Prodej(5);
            Assert.AreEqual(5, obchodnik.PocetPredmetu);
 
            obchodnik.Prodej(20);
            Assert.AreEqual(0, obchodnik.PocetPredmetu);
        }

        [TestMethod]
        public void TestDoplnZbozi()
        { 
            obchodnik.DoplnZbozi(-10);
            Assert.AreEqual(10, obchodnik.PocetPredmetu);

            obchodnik.DoplnZbozi(0);
            Assert.AreEqual(10, obchodnik.PocetPredmetu);

            obchodnik.DoplnZbozi(15);
            Assert.AreEqual(25, obchodnik.PocetPredmetu);
        }

        [TestMethod]
        public void TestOdpocivejObchodnik()
        {
            obchodnik.zdravi = 50;
            obchodnik.energie = 30;

            obchodnik.Odpocivej();

            Assert.AreEqual(55, obchodnik.zdravi);  
            Assert.AreEqual(30, obchodnik.energie);  
        }

        [TestMethod]
        public void TestToString()
        { 
            string vypis = obchodnik.ToString();

            Assert.IsNotNull(vypis);
            Assert.AreNotEqual("", vypis);

            Assert.IsTrue(vypis.Contains("Bebe"));
            Assert.IsTrue(vypis.Contains("Zbrane"));
        }
    }
}
