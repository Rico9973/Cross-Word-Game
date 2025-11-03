using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;

namespace Projet_Jeu
{
    public class Jeu
    {
        Dictionnaire dictionnaire;
        Plateau plateau;
        Joueur[] joueurs;

        public Jeu(Dictionnaire dictionnaire, Plateau plateau, Joueur[] joueurs)
        {
            this.dictionnaire = dictionnaire;
            this.plateau = plateau;
            this.joueurs = joueurs;
        }
        /// <summary>
        /// Voici la fonction qui manipule et organise toute la partie. Elle fonctionne tant que le temps de la partie n'est pas écoulé et chacun des joueurs joue tant que le temps du tour n'est pas écoulé
        /// Les joueurs peuvent choisir autant de mots qu'ils le peuvent durant leur tour. 
        /// </summary>
        /// <param name="DureePartie">Choisi par le joueur, il détermine le temps d'une partie</param>
        /// <param name="DureeTour">Choisi par le joueur, il détermine le temps d'un tour</param>
        public void Partie(TimeSpan DureePartie, TimeSpan DureeTour)
        {

            DateTime debutpartie = DateTime.Now;

            while ((DateTime.Now - debutpartie) < DureePartie)
            {
                for (int i = 0; i < joueurs.Length; i++)
                {
                    Console.WriteLine("C'est au tour de " + joueurs[i].nom + " de jouer.");
                    plateau.toString();
                    DateTime debut_manche = DateTime.Now;
                    TimeSpan tempsRestant = DureeTour;
                    Console.Write("Temps restants (en s): "); 

                    while (DateTime.Now - debut_manche < DureeTour)
                    {
                        
                        
                        Console.Write($"{Math.Round(tempsRestant.TotalSeconds -1)}");

                        // Mise à jour du temps restant
                        tempsRestant = DureeTour - (DateTime.Now - debut_manche);

                        // Pause pour éviter une boucle trop rapide
                        Thread.Sleep(1000);
                        

                        
                           
                        Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop); // Retour en arrière pour effacer le caractère précédent
                        


                        if (Console.KeyAvailable)
                        {
                            Console.WriteLine("\nSaisissez un mot (minimum 2 lettres)"); // ATENTION les mots sont en minuscules dans le dico
                            string mot = Console.ReadLine().ToLower();

                            while (mot.Length < 2)
                            {
                                Console.WriteLine("Saisissez un mot (minimum 2 lettres)");
                                mot = Console.ReadLine().ToLower();
                            }

                            if (dictionnaire.RechDichoRecursif(mot, 0, dictionnaire.dico.Length - 1))
                            {

                                int recherche = plateau.Recherche_Mot(mot, plateau.plateau.GetLength(0) - 1, 0, 0);
                                if (recherche == -1)
                                {
                                    Console.WriteLine("Le mot n'est pas dans le plateau");

                                }
                                else
                                {
                                    Console.WriteLine("Le mot est dans le plateau");
                                    joueurs[i].Add_Mot(mot);
                                    joueurs[i].Add_Score(mot);
                                    plateau.Maj_Plateau();
                                    plateau.toString();
                                    Console.Write("Temps restants (en s): ");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Le mot n'est pas défini dans le dictionnaire.");
                            }
                        }

                        
                    }


                }

            }

            if(DateTime.Now - debutpartie > DureePartie)
            {
                int comp = 0;
                Joueur gagnant = joueurs[0];
                foreach(Joueur elm in joueurs)
                {
                    if(elm.score > gagnant.score)
                    {
                        gagnant = elm;
                    }
                    else if(elm.score == gagnant.score)
                    {
                        comp++;
                    }
                }
                if (comp == joueurs.Length) { Console.WriteLine("Tous les joueurs ont obtenus le même score."); }
                else { Console.WriteLine($"Le temps est écoulé  \n{gagnant.nom} est le gagnant de la partie avec {gagnant.score} points"); }
            }
        }
    }
}
