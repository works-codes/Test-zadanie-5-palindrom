using Microsoft.VisualStudio.TestTools.UnitTesting;
//using System;
//using static Microsoft.VisualStudio.TestPlatform.TestHost.Program;
using Zadanie_5_29_11_2026;

namespace Test_zadanie_5_palindrom
{
    [TestClass]
    public class PalidromCheckerTests
    {
        [TestMethod]
        [DataRow("kajak", true)] //Palindrom (mała litera)
        [DataRow("Kajak", true)] // Palidrom (wielka litera na początku)
        [DataRow("RaDaR", true)] // Palidrom (mieszane litery)
        [DataRow("a", true)] // Pojedynczy znak
        [DataRow("komputer", false)] // Nie jest palindromem
        [DataRow("", false)] // Pusty ciąg znaków
        [DataRow(null, false)] // Wartość null

        public void IsPalidrom_VariousWords_ReturnsExpectedResult(string word, bool expected)
        {
            //===1.ARRANGE (Przygotowanie)===
            var checker = new PalindromeChecker();
            //===2.ACT (Działanie)===
            bool result = checker.IsPalindrome(word);
            //===3.ASSERT (Asercja)===
            Assert.AreEqual(expected, result);
        }
        public void TestMethod1()
        {
        }
    }
}
