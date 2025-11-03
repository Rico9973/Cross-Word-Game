using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Projet_Jeu
{
    public class Dictionnaire
    {
        public string langue;
        public Dictionary<char, int> nb_mot = new Dictionary<char, int>();
        public string[] dico;

        /// <summary>
        /// Constructeur de la classe Dictionnaire
        /// </summary>
        /// <param name="langue">La langue dans laquelle le dictionnaire est écrit</param>
        public Dictionnaire(string langue)
        {
            this.langue = langue;
            this.nb_mot = null;
            this.dico = null;
        }
      


        /// <summary>
        /// Cette fonction va extraire toutes les informations d'un fichier dans une liste de string qui est ensuite inscrite dans l'attribut dico de la classe
        /// </summary>
        /// <param name="chemin">le chemin d'accès du fichier dont on souhaite extraire les informations</param>
        public void Extraire(string chemin)
        {

            List<string> dico_tmp = new List<string>();
            string[] lignes = File.ReadAllLines(chemin);

            foreach(string ligne in lignes)
            {
                string[] mot_ligne = ligne.Split(" ");
                foreach(string mot in mot_ligne)
                {
                    dico_tmp.Add(mot.ToLower());
                }
                    
            }

            this.dico = dico_tmp.ToArray();
        }
        
        /// <summary>
        /// Permet d'afficher toutes les informations d'un Dictionnaire, précisemment toutes les clefs d'accès du dictionnaire et leur nombre d'éléments.  
        /// </summary>
        /// <returns></returns>
        public string toString()
        {
            string s = "Langue: " + this.langue + "\n";
            if (nb_mot != null)
            {
                foreach (var elm in nb_mot)
                {
                    s += "Dictionnaire: " + elm.Key + " : " + elm.Value + "  ";
                }return s;
            }
            else { return "Langue: " + this.langue; }
            
        }

        /// <summary>
        /// Effectue une recherche Récursive utilisant la Dichotomie, c'est à dire qui cherche si le mot est dans la moitié "haute" ou "basse" du tableau puis divise par deux celui ci.
        /// Retourne false si le dictionnaire est nul ou vide, si le mot n'est pas dans le dictionnaire. True si il y est.
        /// </summary>
        /// <param name="mot">Le mot que l'on recherche au sein du tableau dico possédant les valeurs du dictionnaire</param>
        /// <param name="debut">Sera initialisé à 0 et prendra la valeur de "milieu" si le mot est dans la partie haute</param>
        /// <param name="fin">Sera initialisé au plus grand index du tableau et prendra la valeur de "milieu" si le mot est dans la partie basse</param>
        /// <returns></returns>
        public bool RechDichoRecursif(string mot, int debut, int fin)
        {
            if (this.dico == null || this.dico.Length == 0)
            {
                
                return false;

            }

            else
            {
                int milieu = (debut + fin) / 2;

                if (milieu > fin || milieu < debut)
                {
                    return false;
                }

                if (this.dico[milieu] == mot)   
                {
                    return true;
                }
                if (mot.CompareTo(this.dico[milieu]) == 1)
                    
                { 
                    return RechDichoRecursif(mot, milieu + 1, fin);
                }

                else
                {
                    
                    return RechDichoRecursif(mot, debut, milieu - 1);
                }
            }
            
        }


        /// <summary>
        /// Effectue un tri de tableau en utilisant la méthode de tri par fusion de manière récursive. Appelle une autre fontion Fusion();
        /// </summary>
        /// <param name="tableau">Le tableau que l'on souhaite trier</param>
        /// <param name="debut">premier index du tableau que l'on souhaite étudier</param>
        /// <param name="fin">dernier index du tableau que l'on souhaite étudier</param>
        public void TriFusion(string[] tableau, int debut, int fin)
        {
            if (debut < fin)
            {
                int milieu = (debut + fin) / 2;

                TriFusion(tableau, debut, milieu);
                TriFusion(tableau, milieu + 1, fin);

                Fusion(tableau, debut, milieu, fin);
            }
        }

        /// <summary>
        /// Fonction qui effectue la fusion. ELle est appelé par TriFusion. Elle divise de manière récursive par deux le tableaux jusqu'à attenindre un tableau d'un seul élément. Comparer les éléments des sous-listes et les fusionner dans l'ordre croissant alphabétique. 
        /// </summary>
        /// <param name="tableau">Le tableau que l'on souhaite trierparam>
        /// <param name="debut">Premier index du tableau que l'on souhaite étudier</param>
        /// <param name="milieu"></param>
        /// <param name="fin">Dernier index du tableau que l'on souhaite étudier</param>
        public void Fusion(string[] tableau, int debut, int milieu, int fin)
        {
            int taille1 = milieu - debut + 1;
            int taille2 = fin - milieu;

            string[] tableauGauche = new string[taille1];
            string[] tableauDroite = new string[taille2];

            // Remplir les tableaux temporaires
            for (int i = 0; i < taille1; ++i)
            {
                tableauGauche[i] = tableau[debut + i];
            }
            for (int j = 0; j < taille2; ++j)
            {
                tableauDroite[j] = tableau[milieu + 1 + j];
            }

            // Fusion
            int indexGauche = 0, indexDroite = 0;
            int indexGlobal = debut;

            while (indexGauche < taille1 && indexDroite < taille2)
            {
                if (String.Compare(tableauGauche[indexGauche], tableauDroite[indexDroite]) <= 0)
                {
                    tableau[indexGlobal] = tableauGauche[indexGauche];
                    indexGauche++;
                }
                else
                {
                    tableau[indexGlobal] = tableauDroite[indexDroite];
                    indexDroite++;
                }
                indexGlobal++;
            }

            // Copier les éléments restants de tableauGauche (s'il y en a)
            while (indexGauche < taille1)
            {
                tableau[indexGlobal] = tableauGauche[indexGauche];
                indexGauche++;
                indexGlobal++;
            }

            // Copier les éléments restants de tableauDroite (s'il y en a)
            while (indexDroite < taille2)
            {
                tableau[indexGlobal] = tableauDroite[indexDroite];
                indexDroite++;
                indexGlobal++;
            }
        }

        /// <summary>
        /// Compte le nombre de mots par lettre dans le dictionnaire.
        /// </summary>
        public void Innit_NbMot()
        {
            Dictionary<char, int> dico_tmp = new Dictionary<char, int>();
            string[] lignes = File.ReadAllLines(@"Lettre.txt");
            foreach(string line in lignes)
            {
                int s = 0;
                for(int i = 0; i < this.dico.Length; i++)
                {
                    if (this.dico[i][0] == line[0])
                    {
                        s++;
                    }
                }
                dico_tmp.Add(line[0],s);
            }
            this.nb_mot = dico_tmp;

            


        }
    }
}
