
namespace Projet_Jeu
{
    public class Plateau
    {
        public char[,] plateau;

        public Plateau()
        {
            this.plateau = new char[8, 8];
        }

        /// <summary>
        /// Affiche la matrice de char plateau.
        /// </summary>
        public void toString()
        {
            for (int i = 0; i < this.plateau.GetLength(0); i++)
            {
                for (int j = 0; j < this.plateau.GetLength(1); j++)
                {
                    Console.Write(this.plateau[i, j] + " ");
                }
                Console.WriteLine();
            }
        }


        /// <summary>
        /// Enregistre tout le plateau dans un fichier dont le chemin est passé en paramètre
        /// </summary>
        /// <param name="nomfile"> chemin d'accès au fichier dans lequel on sauvegarde les données</param>
        public void toFile(string nomfile)
        {

            string[] lignes = new string[this.plateau.GetLength(0)]; //tableau de ligne du type a;b;c;d;e | f;g;h;i;j |...
            for (int i = 0; i < this.plateau.GetLength(0); i++)
            {
                string[] mot_lignes = new string[this.plateau.GetLength(1)];
                for (int j = 0; j < this.plateau.GetLength(1); j++)
                {
                    mot_lignes[j] = this.plateau[i, j].ToString();
                }
                lignes[i] = string.Join(";", mot_lignes);

            }
            File.WriteAllLines(nomfile, lignes);
        }

        /// <summary>
        /// Lit et enregistre en supprimant les ';', dans notre plateau, un plateau inscrit dans un fichier dont le chemin est passé en paramètre.
        /// </summary>
        /// <param name="nomfile">chemin d'accès au fichier dans lequel on enregistre les données</param>
        public void toRead(string nomfile)
        {

            string FilePath = @nomfile;
            string[] lignes = File.ReadAllLines(FilePath);

            this.plateau = new char[8, 8];

            for (int i = 0; i < lignes.Length; i++)
            {
                string[] lettre_ligne = lignes[i].Split(";");
                for (int j = 0; j < lettre_ligne.Length; j++)
                {
                    this.plateau[i, j] = Convert.ToChar(lettre_ligne[j]);
                }

            }

        }

        /// <summary>
        /// Cette fonction crée un plateau aléatoirement à partir du fichier Lettre.txt qui possède le nombre maximum d'apparition de chaque lettre par plateau. 
        /// (IL FAUT BIEN utiliser le fichier qui a été modifié au préalable par nos soins.
        /// </summary>
        public void Mat_Aleatoire()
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

            Random r = new Random();
            for (int i = 0; i < this.plateau.GetLength(0); i++)
            {
                for (int j = 0; j < this.plateau.GetLength(1); j++)
                {
                    int index = r.Next(0, 26);

                    if (Convert.ToInt32(lettresClean[index, 1]) != 0)
                    {

                        this.plateau[i, j] = Convert.ToChar(lettresClean[index, 0]);
                        int n = Convert.ToInt32(lettresClean[index, 1]);
                        lettresClean[index, 1] = Convert.ToString(n - 1);
                    }
                    else { j--; }

                }
            }
        }



        //***********************************************RECHERCHE ET MISE A JOUR **********************************************

        /// <summary>
        /// Utilisée par la fonction de recherche de mot, elle permet de rechercher si la lettre du dessus est égale à la lettre suivante dans le mot recherché.
        /// </summary>
        /// <param name="lettre"> Lettre du mot que l'on recherche lors de cette étape de la recherche du mot</param>
        /// <param name="ligne">Première coordonnée de la position actuelle dans le tableau</param>
        /// <param name="col">Deuxième coordonnée de la position actuelle dans le tableau</param>
        /// <returns></returns>
        public int RechercheVert(char lettre, int ligne, int col)
        {
            int res = 0;
            // 1: OUI 0: NON
            if (ligne != 0)
            {
                if (this.plateau[ligne - 1, col] == lettre) { res = 1; }
            }

            else { res = 0; }

            return res;
        }
        /// <summary>
        /// Utilisée par la fonction de recherche de mot, elle permet de rechercher si la lettre de droite est égale à la lettre suivante dans le mot recherché.
        /// </summary>
        /// <param name="lettre"> Lettre du mot que l'on recherche lors de cette étape de la recherche du mot</param>
        /// <param name="ligne">Première coordonnée de la position actuelle dans le tableau</param>
        /// <param name="col">Deuxième coordonnée de la position actuelle dans le tableau</param>
        /// <returns></returns>
        
        //1: OUI à droite -1:OUI A GAUCHE 0: NON
        public int RechercheD(char lettre, int ligne, int col)
        {
            
            int res = 0;
            if (col != this.plateau.GetLength(1) - 1)
            {
                if (this.plateau[ligne, col + 1] == lettre) { res = 1; }
            }
            return res;
        }

        /// <summary>
        /// Utilisée par la fonction de recherche de mot, elle permet de rechercher si la lettre de gauche est égale à la lettre suivante dans le mot recherché.
        /// </summary>
        /// <param name="lettre"> Lettre du mot que l'on recherche lors de cette étape de la recherche du mot</param>
        /// <param name="ligne">Première coordonnée de la position actuelle dans le tableau</param>
        /// <param name="col">Deuxième coordonnée de la position actuelle dans le tableau</param>
        /// <returns></returns>
        public int RechercheG(char lettre, int ligne, int col)
        {
            int res = 0;
            if (col != 0)
            {
                if (this.plateau[ligne, col - 1] == lettre) { res = -1; }
            }

            return res;
        }
        //  ----------------------------| -2: NO | 1: NE |--------------
        /// <summary>
        /// Utilisée par la fonction de recherche de mot, elle permet de rechercher si la lettre du dessus à gauche est égale à la lettre suivante dans le mot recherché.
        /// </summary>
        /// <param name="lettre"> Lettre du mot que l'on recherche lors de cette étape de la recherche du mot</param>
        /// <param name="ligne">Première coordonnée de la position actuelle dans le tableau</param>
        /// <param name="col">Deuxième coordonnée de la position actuelle dans le tableau</param>
        /// <returns></returns>

        public int RechercheDiagoNO(char lettre, int ligne, int col)
        {
            int res = 0;
            if (ligne != 0 && col != 0)
            {
                if (this.plateau[ligne - 1, col - 1] == lettre) { res = -2; }
            }
            return res;
        }
        /// <summary>
        /// Utilisée par la fonction de recherche de mot, elle permet de rechercher si la lettre du dessus à droite est égale à la lettre suivante dans le mot recherché.
        /// </summary>
        /// <param name="lettre"> Lettre du mot que l'on recherche lors de cette étape de la recherche du mot</param>
        /// <param name="ligne">Première coordonnée de la position actuelle dans le tableau</param>
        /// <param name="col">Deuxième coordonnée de la position actuelle dans le tableau</param>
        /// <returns></returns>

        public int RechercheDiagoNE(char lettre, int ligne, int col)
        {
            int res = 0;
            if (ligne != 0 && col != this.plateau.GetLength(1) - 1)
            {
                if (this.plateau[ligne - 1, col + 1] == lettre) { res = 1; }
            }
            return res;
        }

        /// <summary>
        /// Fonction Récursive qui recherche l'existence d'un mot dans le plateau de jeu. Pour ceci, on cherche lettre par lettre autour de la position actuelle en commençant toujours sur la base du plateau. 
        /// De plus, cette fonction vide le plateau si le mot a bien été trouvé. 
        /// </summary>
        /// <param name="mot">Le mot recherché : constant</param>
        /// <param name="ligne">Ligne actuelle à laquelle on se trouve sur la plateau</param>
        /// <param name="colonne">Colonne actuelle à laquelle on se trouve sur la plateau</param>
        /// <param name="index">index actuelle de la lettre du mot que l'on recherche à ce moment</param>
        /// <returns></returns>

        public int Recherche_Mot(string mot, int ligne, int colonne = 0, int index = 0)
        {
            if (index == mot.Length - 1) { return 1; }   // Si on a réussi à incrémenter la valeur de index jusqu'à la taille du mot cela signifie que tout le mot a été trouvé donc on retourne la condition d'arrêt
            if (ligne > this.plateau.GetLength(0) - 1 || colonne > this.plateau.GetLength(1) - 1 || colonne < 0 || ligne < 0)  // Cela signifie que l'on a parcouru le Plateau depuis la case en bas à gauche jusqu'à celle en haut à droite, alors le mot n'est pas présent.
            {
                Console.WriteLine(ligne + " " + colonne);
                return -1;
            }


            if (this.plateau[ligne, colonne] == mot[index])
            {

                this.plateau[ligne, colonne] = ' ';
                if (RechercheD(mot[index + 1], ligne, colonne) == 1)
                {
                    if (Recherche_Mot(mot, ligne, colonne + 1, index + 1) == 1)
                    {
                        this.plateau[ligne, colonne + 1] = ' ';
                        return 1;
                    }
                }

                if (RechercheG(mot[index + 1], ligne, colonne) == -1)
                {
                    if (Recherche_Mot(mot, ligne, colonne - 1, index + 1) == 1)
                    {
                        this.plateau[ligne, colonne - 1] = ' ';
                        return 1;
                    }
                }

                if (RechercheVert(mot[index + 1], ligne, colonne) == 1)
                {
                    if (Recherche_Mot(mot, ligne - 1, colonne, index + 1) == 1)
                    {
                        this.plateau[ligne - 1, colonne] = ' ';
                        return 1;
                    }
                }

                if (RechercheDiagoNO(mot[index + 1], ligne, colonne) == -2)
                {
                    if (Recherche_Mot(mot, ligne - 1, colonne - 1, index + 1) == 1)
                    {
                        this.plateau[ligne - 1, colonne - 1] = ' ';
                        return 1;
                    }
                }

                if (RechercheDiagoNE(mot[index + 1], ligne, colonne) == 1)
                {
                    if (Recherche_Mot(mot, ligne - 1, colonne + 1, index + 1) == 1)
                    {
                        this.plateau[ligne - 1, colonne + 1] = ' ';
                        return 1;
                    }
                }
                this.plateau[ligne, colonne] = mot[index];
                return Recherche_Mot(mot, this.plateau.GetLength(1) - 1, colonne + 1, index); 
            }
            else
            {
                return Recherche_Mot(mot, this.plateau.GetLength(1) - 1, colonne + 1, index);
            }
        }


        /// <summary>
        /// Fait "tomber" les lettres qui se trouve au dessus des cases vidées par la fonction recherche pour mettre à jour le plateau de jeu.
        /// </summary>
        public void Maj_Plateau()
        {
            for (int i = 0; i < this.plateau.GetLength(0); i++)
            {
                char tmp = 'c';
                int x, y;
                for (int j = 0; j < this.plateau.GetLength(1); j++)
                {
                    if (i != 0 && this.plateau[i, j] == ' ' && this.plateau[i - 1, j] != ' ')
                    {
                        x = i;
                        y = j;
                        while (x != 0)
                        {
                            tmp = this.plateau[x - 1, y];
                            this.plateau[x - 1, y] = ' ';
                            this.plateau[x, y] = tmp;
                            x--;
                        }
                    }
                }
            }
        }
    }
}




