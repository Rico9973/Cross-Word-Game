using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_Jeu
{
    internal class Joueur
    {
        public string nom;
        public List<string> mot_trouve;
        public int score;


        public Joueur(string nom)
        {
            this.nom = nom;
            this.mot_trouve = new List<string>();
            this.score = 0;
        }
        /// <summary>
        /// Permet de récupérer la valeur de la liste de mot_trouve
        /// </summary>
        public List<string> MotTrouvé
        {
            get { return mot_trouve; }
        }

        /// <summary>
        /// Permet d'ajouter un nouveau mot qui a été trouvé par le joueur dans la liste des mots qu'il a trouvé auparavant.
        /// </summary>
        /// <param name="mot">Le mot a ajouté dans la liste</param>
        public void Add_Mot(string mot)
        {
            mot_trouve.Add(mot);
        }

        /// <summary>
        /// Permet d'afficher toutes les informations d'un Joueur.
        /// </summary>
        /// <returns></returns>
        public string toString()
        {
            string s = "Nom: " + this.nom + "\nMots trouvés: ";
            foreach (string elm in mot_trouve)
            {
                s += elm + " ";
            }
            s += "\nScore: " + this.score;

            return s;
        }

        /// <summary>
        /// Cette fonction permet de récupérer les informations du document Lettre.txt et de les implémenter dans un tableau en supprimant les virgules qui gênent l'étude et l'utilisation du doc.
        /// </summary>
        /// <returns></returns>
        public string[,] CleanLettre()
        {
            string nomFile = @"Lettre.txt";
            string[,] lettresClean = new string[26, 3];
            string[] lignes = File.ReadAllLines(nomFile);
            for (int i = 0; i < lignes.Length; i++)
            {
                string[] lignesClean = lignes[i].Split(',');
                for (int j = 0; j < lignesClean.Length; j++)
                {
                    lettresClean[i, j] = lignesClean[j];

                }
            }

            return lettresClean;
        }

        /// <summary>
        /// Permet d'ajouter à l'attribut score de la classe, le score supplémentaire d'un mot qui a été trouvé par ce joueur.
        /// </summary>
        /// <param name="mot"> le mot dont on cherche la valeur en terme de score que l'on va rajouter à l'attribut score.</param>
        public void Add_Score(string mot)
        {

            string[,] lettresClean = CleanLettre();
            for (int i = 0; i < mot.Length; i++)
            {
                int n = 0;

                while (Convert.ToString(mot[i]) != lettresClean[n, 0])
                {
                    n++;
                }
                this.score += Convert.ToInt32(lettresClean[n, 2]);
            }

        }

        /// <summary>
        /// Cherche si un mot en particulier existe dans la liste - attribut d'un Joueur -  des mots trouvés.
        /// </summary>
        /// <param name="mot"> mot que l'on cherche dans la liste.</param>
        /// <returns></returns>
        public bool Contient(string mot)
        {
            bool rep = false;
            foreach (string elm in mot_trouve)
            {
                if (elm == mot)
                {
                    rep = true;
                }
            }
            return rep;
        }
    }
}