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
    public class JoueurTests
    {
        [TestMethod()]
        public void Add_MotTest()
        {
            Joueur A = new Joueur("Michel");
            A.Add_Mot("oui");
            bool c = A.Contient("oui");
            Assert.IsTrue(c);
        }

        [TestMethod()]
        public void Add_ScoreTest()
        {
            Joueur A = new Joueur("Michel");
            A.Add_Score("mot");
            int n = A.score;
            //Avec m = 2, o = t = 1 d'apres notre Lettre.txt
            Assert.AreEqual(n, 4);
        }

        [TestMethod()]
        public void ContientTest()
        {
            Joueur A = new Joueur("Michel");
            A.Add_Mot("oui");
            Assert.IsTrue(A.Contient("oui"));
        }

        [TestMethod()]
        public void toStringTest()
        {
            Joueur joueur = new Joueur("k");
            joueur.Add_Score("mot");
            joueur.Add_Mot("mot");
            string s = "Nom: k\nMots trouvés: mot \nScore: 4";
            string test = joueur.toString();
            Assert.AreEqual(test, s);
        }
    }
}