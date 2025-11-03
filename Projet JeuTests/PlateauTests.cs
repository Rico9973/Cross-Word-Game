using Microsoft.VisualStudio.TestTools.UnitTesting;
using Projet_Jeu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Jeu.Tests
{
    [TestClass()]
    public class PlateauTests
    {
        [TestMethod()]
        public void Recherche_MotTest()
        {
            Plateau p = new Plateau();
            p.toRead(@"Test1.csv");
            //On sait que le mot "maison" existe dans ce fichier.
            int n = p.Recherche_Mot("maison", p.plateau.GetLength(0)-1);

            Assert.AreEqual(1, n);
        }
    }
}