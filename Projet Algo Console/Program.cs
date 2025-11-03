// See https://aka.ms/new-console-template for more information
using Projet_Jeu;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Transactions;

namespace Projet_Jeu
{
    class Program
    {
        static void Main()
        {
            //************************************TEST CLASSE JOUEUR**************************************************

            //Joueur j1 = new Joueur("Richard");
            //j1.Add_Mot("salut");
            //j1.Add_Score(1);
            //j1.Contient("salut");
            //Console.WriteLine(j1.toString());




            //************************************TEST CLASSE DICTIONNAIRE*************************************************

            //string chemin = @"C:\Users\richa\source\repos\POO\Projet Jeu\Mots_Français.txt";
            //Dictionnaire dico1 = new Dictionnaire("français");
            //dico1.Extraire(chemin);

            ////foreach (string elm in dico1.dico)
            ////{
            ////    Console.Write(elm);
            ////}

            //dico1.TriFusion(dico1.dico, 0, dico1.dico.Length-1);
            //Console.WriteLine(dico1.RechDichoRecursif("ZWANZAT", 0, dico1.dico.Length -1));

            //dico1.Innit_NbMot();


            //string[] lignes = File.ReadAllLines(@"C:\Users\richa\source\repos\POO\Projet Jeu\Lettre.txt");
            //int s = 0;
            //foreach(string line in lignes)
            //{
            //    s += dico1.nb_mot[line[0]];
            //}
            //Console.WriteLine(s + " " + dico1.dico.Length);




            //************************************TEST CLASSE PLATEAU**************************************************
            //string FilePath = @"Test1.csv";

            //Plateau p = new Plateau();
            //p.toRead(FilePath);

            //for (int i = 0; i < p.plateau.GetLength(0); i++)
            //{
            //    for (int j = 0; j < p.plateau.GetLength(1); j++)
            //    {
            //        Console.Write(p.plateau[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            //p.toFile(@"toFile.csv");
            ////p.Mat_Aleatoire();
            ////for (int i = 0; i < p.plateau.GetLength(0); i++)
            ////{
            ////    for (int j = 0; j < p.plateau.GetLength(1); j++)
            ////    {
            ////        Console.Write(p.plateau[i, j] + " ");
            ////    }
            ////    Console.WriteLine();
            ////}


            //string mot = Console.ReadLine();
            //while (mot.Length < 2)
            //{
            //    Console.WriteLine("Le mot doit contenir au moins 2 lettres");
            //    mot = Console.ReadLine();
            //}
            //while (mot != "stop")
            //{
            //    int c = p.Recherche_Mot(mot, p.plateau.GetLength(0) - 1, 0, 0);

            //    if (c == 1)
            //    {
            //        Console.WriteLine("Le mot est dans le plateau");
            //    }

            //    if (c == -1)
            //    {
            //        Console.WriteLine("Le mot n'est pas dans le plateau");
            //    }

            //    p.Maj_Plateau();
            //    for (int i = 0; i < p.plateau.GetLength(0); i++)
            //    {
            //        for (int j = 0; j < p.plateau.GetLength(1); j++)
            //        {
            //            Console.Write(p.plateau[i, j] + " ");
            //        }
            //        Console.WriteLine();
            //    }

            //    mot = Console.ReadLine();
            //}

            //*******************************************JOUEUR**************************************
            Console.WriteLine("Nombre de joueur (2 ou +) : ");
            int nb_joueur = Convert.ToInt32(Console.ReadLine());

            while (nb_joueur < 2)
            {
                Console.WriteLine("[ERREUR] Nombre de joueur (2 ou +) : ");
                nb_joueur = Convert.ToInt32(Console.ReadLine());
            }

            Joueur[] j = new Joueur[nb_joueur];

            for (int i = 1; i <= nb_joueur; i++)
            {
                Console.WriteLine("Entrez le prénom du joueur " + i + " :");
                j[i - 1] = new Joueur(Console.ReadLine());
            }



            //*******************************************DICTIONNAIRE**************************************
            string chemin = @"Mots_Français.txt";
            Dictionnaire dico1 = new Dictionnaire("français");


            dico1.Extraire(chemin);
            dico1.TriFusion(dico1.dico, 0, dico1.dico.Length - 1);


            //*******************************************PLATEAU**************************************



            Plateau p = new Plateau();

            Console.WriteLine("Souhaitez vous un plateau aléatoire (Y/N)");
            string rep = Console.ReadLine();
            while (rep != "Y" && rep != "N")
            {
                Console.WriteLine("[ERREUR] Souhaitez vous un plateau aléatoire (Y/N)");
                rep = Console.ReadLine();

            }

            if (rep == "Y")
            {
                p.Mat_Aleatoire();
            }

            else
            {
                p.toRead(@"Test1.csv");
            }
            int duréePartie = 0;
            int duréeManche = 0;
            do
            {
                Console.WriteLine("A combien de temps souhaitez vous initialiser la durée de la partie? (en secondes)");
                duréePartie = Convert.ToInt32(Console.ReadLine());
            } while (duréePartie <= 0);
            do
            {
                Console.WriteLine("A combien de temps souhaitez vous initialiser la durée d'une manche? (en secondes)");
                duréeManche = Convert.ToInt32(Console.ReadLine());
            } while (duréeManche <= 0);
            Jeu mot_croise = new Jeu(dico1, p, j);
            mot_croise.Partie(TimeSpan.FromSeconds(duréePartie), TimeSpan.FromSeconds(duréeManche));







        }



    }
}
