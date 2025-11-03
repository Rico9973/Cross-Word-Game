using Projet_Jeu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Algo_Interface2
{

    public partial class Form1 : Form
    {
        //INITIALISATION DES INSTANCES
        Plateau p = new Plateau();
        string chemin = @"Mots_Français.txt";

        Dictionnaire dico1 = new Dictionnaire("français");

        bool valintimerp = false;
        bool valintimerm = false;

        decimal value1 = 60;
        decimal value2 = 120;

        int scorej1 = 0;
        int scorej2 = 0;


        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(1600, 1200);
            dico1.Extraire(chemin);
            dico1.TriFusion(dico1.dico, 0, dico1.dico.Length - 1);




            //INITIALISATION TAILLE ET POSITION DE TOUTES LES BOXS 
            play_button.Size = new Size(500, 200);  // Ajustez la taille 
            play_button.Location = new Point(550, 350);  // Ajustez la position 
            Controls.Add(play_button);

            //Joueur 1
            jlabel1.Size = new Size(200, 200);
            jlabel1.Location = new Point(50, 50);

            j1.Size = new Size(400, 200);
            j1.Location = new Point(50, 75);

            //Joueur 2
            jlabel2.Size = new Size(200, 200);
            jlabel2.Location = new Point(50, 100);

            j2.Size = new Size(400, 200);
            j2.Location = new Point(50, 125);

            //Check case plateau aléatoire
            aleatoire.Size = new Size(300, 300);
            aleatoire.Location = new Point(50, 175);

            //Entrée temps partie
            temps_partie.Size = new Size(200, 200);
            temps_partie.Location = new Point(50, 225);

            temps_partietext.Size = new Size(400, 200);
            temps_partietext.Location = new Point(50, 250);

            //Entrée temps manche
            temps_manche.Size = new Size(200, 200);
            temps_manche.Location = new Point(50, 275);

            temps_manchetext.Size = new Size(400, 200);
            temps_manchetext.Location = new Point(50, 300);

            //Entrée mot proposé
            mot.Size = new Size(1000, 300);
            mot.Location = new Point(250, 850);
            mot.Visible = false;

            timer_manchelb2.Visible = false;
            timer_partielb.Visible = false;

            joueur1_score.Visible = false;
            
            joueur1_score.Size = new Size(400, 200);
            joueur1_score.Location = new Point(50, 100);
            joueur1_score.Font = new Font("Arial", 30, FontStyle.Bold);

            joueur2_score.Visible = false;
              
            joueur2_score.Size = new Size(400, 200);
            joueur2_score.Location = new Point(50, 150);
            joueur2_score.Font = new Font("Arial", 30, FontStyle.Bold);

            mot.KeyDown += mot_KeyDown; //Associer l'événement

            timer_partielb.Location = new Point(1300, 50);
            timer_partielb.Size = new Size(100, 100);
            timer_partielb.Font = new Font("Arial", 20, FontStyle.Bold);
            timer_partielb.Visible = false;
            Controls.Add(timer_partielb);

            tourlb.Visible = false;
            tourlb.Size = new Size(400, 200);
            tourlb.Location = new Point(50, 200);
            tourlb.Font = new Font("Arial", 20, FontStyle.Bold);

            


            timer_manchelb2.Location = new Point(50, 50);
            timer_manchelb2.Size = new Size(100, 100);
            timer_manchelb2.Font = new Font("Arial", 20, FontStyle.Bold);
            timer_manchelb2.Visible = false;
            timer_manchelb2.BringToFront();

            timer_manche.Interval = 1000;

           
            

            Controls.Add(timer_manchelb2);

            



        }

        private void Timer_manche_Tick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }


        //**********************************AFFICHAGE DU PLATEAU****************************************
        private void afficherPlat()
        {
            for (int i = 0; i < p.plateau.GetLength(0); i++)
            {
                PictureBox tiles;
                for (int j = 0; j < p.plateau.GetLength(1); j++)
                {
                    tiles = new PictureBox();
                    tiles.Size = new Size(100, 100);
                    tiles.Location = new Point(400 + 100 * j, 100 * i);

                    if (p.plateau[i,j] == ' ')
                    {
                        tiles.ImageLocation = $"alphabet/blanc.png";
                    }
                    else
                    {
                        tiles.ImageLocation = $"alphabet/{p.plateau[i, j].ToString().ToUpper()}.png";
                    }
                    
                    Controls.Add(tiles);
                    tiles.BringToFront();
                }

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
            //CHANGEMENT DE PAGE: AFFICHAGE -> PLATEAU:ON AUTRES:OFF
            play_button.Visible = false;

            mot.Visible = true;
            timer_manchelb2.Visible = true;
            timer_partielb.Visible = true;

            j1.Visible = false;
            jlabel1.Visible = false;
            j2.Visible = false;
            jlabel2.Visible = false;

            temps_partie.Visible = false;
            temps_partietext.Visible = false;

            temps_manche.Visible = false;
            temps_manchetext.Visible = false;

            

            aleatoire.Visible = false;
            joueur1_score.Text = j1.Text + ": " + scorej1;
            joueur2_score.Text = j2.Text + ": " + scorej2;
            joueur1_score.Visible = true;
            joueur2_score.Visible = true;

            tourlb.Visible = true;
            tourlb.Text = "C'est au tour de " + j1.Text;




            bool rep = aleatoire.Checked;
            if (rep == true)
            {
                p.Mat_Aleatoire();

            }

            else
            {
                p.toRead(@"Test1.csv");
            }


            afficherPlat();


            //PARAMETRAGE PAR DEFAUT SI AUCUNE CASE EST REMPLIE
            if(j1.TextLength == 0)
            {
                j1.Text = "Joueur 1";
            }

            if(j2.TextLength == 0)
            {
                j2.Text = "Joueur 1";
            }

            if(temps_manchetext.TextLength == 0)
            {
                temps_manchetext.Text = "20";
            }

            if (temps_partietext.TextLength == 0)
            {
                temps_manchetext.Text = "120";
            }


            try
            {
                value1 = Convert.ToDecimal(temps_manchetext.Text);
                value2 = Convert.ToDecimal(temps_partietext.Text);
            }

            catch(System.FormatException){
                MessageBox.Show(" Vous n'avez pas entrez de valeur temporel");
            }
            

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void j1_TextChanged(object sender, EventArgs e)
        {

        }

        private void aléatoire_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mot_TextChanged(object sender, EventArgs e)
        {

        }
        private void mot_KeyDown(object sender, KeyEventArgs e)
        {

            // Vérifiez si la touche "Entrée" a été pressée
            if (e.KeyCode == Keys.Enter)
            {
                // Affichez chaque image sur l'interface

                if (dico1.RechDichoRecursif(mot.Text, 0, dico1.dico.Length - 1))
                {
                    int recherche = p.Recherche_Mot(mot.Text, p.plateau.GetLength(0) - 1, 0, 0);
                    if (recherche == -1)
                    {
                        MessageBox.Show("Le mot n'est pas dans le tableau");

                    }
                    else
                    {

                        p.Maj_Plateau();
                        afficherPlat();

                        if(tourlb.Text == "C'est au tour de " + j1.Text)
                        {
                            scorej1+= mot.TextLength;
                            joueur1_score.Text = j1.Text + ": "+ scorej1;
                        }

                        else
                        {
                            scorej2 += mot.TextLength;
                            joueur2_score.Text = j2.Text +": "+ scorej2;
                        }
                    }
                    
                }
                mot.Text = "";







            }


        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void label1_Click_3(object sender, EventArgs e)
        {



        }
        //Décrémenter le timer chaques secondes -> valeur du timer stockés dans un labels pour afficher le timer
        private void timer_manche_Tick(object sender, EventArgs e)
        {
            
            timer_manchelb2.Text = value1.ToString();
            value1--;

            if (value1 <= 0)
            {
                if (timer_partie.Enabled)
                {
                    value1 = Convert.ToDecimal(temps_manchetext.Text);
                    if(tourlb.Text == "C'est au tour de " + j1.Text)
                    {
                        tourlb.Text = "C'est au tour de " + j2.Text;
                    }
                    else
                    {
                        tourlb.Text = "C'est au tour de " + j1.Text;
                    }
                }

            }
        }


        //Décrémenter le timer chaques secondes -> valeur du timer stockés dans un labels pour afficher le timer
        private void timer_partie_Tick(object sender, EventArgs e)
        {
            
            
            timer_partielb.Text = value2.ToString();
            value2--;

            if(value2 <= 0)
            {
                timer_partie.Stop();
                timer_partie.Enabled = false;

                string gagant = j1.Text;

                if(scorej1 == scorej2)
                {
                    gagant = j1.Text + " et " + j2.Text;
                }
                if(scorej2> scorej1)
                {
                    gagant = j2.Text;
                }

                MessageBox.Show("Le gagnant est " + gagant);
                
            }

           
           
        }

       
    }
}
