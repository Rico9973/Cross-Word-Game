namespace Algo_Interface2
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.play_button = new System.Windows.Forms.Button();
            this.mot = new System.Windows.Forms.TextBox();
            this.j1 = new System.Windows.Forms.TextBox();
            this.j2 = new System.Windows.Forms.TextBox();
            this.aleatoire = new System.Windows.Forms.CheckBox();
            this.jlabel1 = new System.Windows.Forms.Label();
            this.jlabel2 = new System.Windows.Forms.Label();
            this.temps_partie = new System.Windows.Forms.Label();
            this.temps_manche = new System.Windows.Forms.Label();
            this.temps_partietext = new System.Windows.Forms.TextBox();
            this.temps_manchetext = new System.Windows.Forms.TextBox();
            this.timer_manche = new System.Windows.Forms.Timer(this.components);
            this.timer_manchelb = new System.Windows.Forms.Label();
            this.timer_partielb = new System.Windows.Forms.Label();
            this.timer_manchelb2 = new System.Windows.Forms.Label();
            this.joueur1_score = new System.Windows.Forms.Label();
            this.joueur2_score = new System.Windows.Forms.Label();
            this.timer_partie = new System.Windows.Forms.Timer(this.components);
            this.tourlb = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // play_button
            // 
            this.play_button.Image = global::Algo_Interface2.Properties.Resources.play_button1;
            this.play_button.Location = new System.Drawing.Point(1338, -444);
            this.play_button.Name = "play_button";
            this.play_button.Size = new System.Drawing.Size(397, 204);
            this.play_button.TabIndex = 0;
            this.play_button.UseVisualStyleBackColor = true;
            this.play_button.Click += new System.EventHandler(this.button1_Click);
            // 
            // mot
            // 
            this.mot.Location = new System.Drawing.Point(182, 345);
            this.mot.Name = "mot";
            this.mot.Size = new System.Drawing.Size(100, 31);
            this.mot.TabIndex = 2;
            this.mot.TextChanged += new System.EventHandler(this.mot_TextChanged);
            // 
            // j1
            // 
            this.j1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.j1.Location = new System.Drawing.Point(1239, 236);
            this.j1.Name = "j1";
            this.j1.Size = new System.Drawing.Size(100, 31);
            this.j1.TabIndex = 3;
            this.j1.TextChanged += new System.EventHandler(this.j1_TextChanged);
            // 
            // j2
            // 
            this.j2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.j2.Location = new System.Drawing.Point(1257, 345);
            this.j2.Name = "j2";
            this.j2.Size = new System.Drawing.Size(100, 31);
            this.j2.TabIndex = 4;
            // 
            // aleatoire
            // 
            this.aleatoire.AutoSize = true;
            this.aleatoire.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.aleatoire.Location = new System.Drawing.Point(1257, 478);
            this.aleatoire.Name = "aleatoire";
            this.aleatoire.Size = new System.Drawing.Size(204, 29);
            this.aleatoire.TabIndex = 5;
            this.aleatoire.Text = "plateau aléatoire";
            this.aleatoire.UseVisualStyleBackColor = false;
            this.aleatoire.CheckedChanged += new System.EventHandler(this.aléatoire_CheckedChanged);
            // 
            // jlabel1
            // 
            this.jlabel1.AutoSize = true;
            this.jlabel1.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.jlabel1.Location = new System.Drawing.Point(1257, 175);
            this.jlabel1.Name = "jlabel1";
            this.jlabel1.Size = new System.Drawing.Size(108, 25);
            this.jlabel1.TabIndex = 6;
            this.jlabel1.Text = "Joueur 1: ";
            this.jlabel1.Click += new System.EventHandler(this.label1_Click);
            // 
            // jlabel2
            // 
            this.jlabel2.AutoSize = true;
            this.jlabel2.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.jlabel2.Location = new System.Drawing.Point(1285, 298);
            this.jlabel2.Name = "jlabel2";
            this.jlabel2.Size = new System.Drawing.Size(108, 25);
            this.jlabel2.TabIndex = 7;
            this.jlabel2.Text = "Joueur 2: ";
            // 
            // temps_partie
            // 
            this.temps_partie.AutoSize = true;
            this.temps_partie.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.temps_partie.Location = new System.Drawing.Point(116, 170);
            this.temps_partie.Name = "temps_partie";
            this.temps_partie.Size = new System.Drawing.Size(181, 25);
            this.temps_partie.TabIndex = 8;
            this.temps_partie.Text = "Temps de Partie: ";
            // 
            // temps_manche
            // 
            this.temps_manche.AutoSize = true;
            this.temps_manche.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.temps_manche.Location = new System.Drawing.Point(111, 208);
            this.temps_manche.Name = "temps_manche";
            this.temps_manche.Size = new System.Drawing.Size(208, 25);
            this.temps_manche.TabIndex = 9;
            this.temps_manche.Text = "Temps par manche: ";
            // 
            // temps_partietext
            // 
            this.temps_partietext.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.temps_partietext.Location = new System.Drawing.Point(129, 267);
            this.temps_partietext.Name = "temps_partietext";
            this.temps_partietext.Size = new System.Drawing.Size(100, 31);
            this.temps_partietext.TabIndex = 10;
            // 
            // temps_manchetext
            // 
            this.temps_manchetext.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.temps_manchetext.Location = new System.Drawing.Point(116, 308);
            this.temps_manchetext.Name = "temps_manchetext";
            this.temps_manchetext.Size = new System.Drawing.Size(100, 31);
            this.temps_manchetext.TabIndex = 11;
            // 
            // timer_manche
            // 
            this.timer_manche.Enabled = true;
            this.timer_manche.Interval = 1000;
            this.timer_manche.Tick += new System.EventHandler(this.timer_manche_Tick);
            // 
            // timer_manchelb
            // 
            this.timer_manchelb.AutoSize = true;
            this.timer_manchelb.BackColor = System.Drawing.SystemColors.ControlDark;
            this.timer_manchelb.ForeColor = System.Drawing.Color.Black;
            this.timer_manchelb.Location = new System.Drawing.Point(618, 102);
            this.timer_manchelb.Name = "timer_manchelb";
            this.timer_manchelb.Size = new System.Drawing.Size(0, 25);
            this.timer_manchelb.TabIndex = 12;
            this.timer_manchelb.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // timer_partielb
            // 
            this.timer_partielb.AutoSize = true;
            this.timer_partielb.BackColor = System.Drawing.SystemColors.ControlDark;
            this.timer_partielb.Location = new System.Drawing.Point(707, 100);
            this.timer_partielb.Name = "timer_partielb";
            this.timer_partielb.Size = new System.Drawing.Size(142, 25);
            this.timer_partielb.TabIndex = 13;
            this.timer_partielb.Text = "timer_partielb";
            this.timer_partielb.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // timer_manchelb2
            // 
            this.timer_manchelb2.AutoSize = true;
            this.timer_manchelb2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.timer_manchelb2.Location = new System.Drawing.Point(796, 19);
            this.timer_manchelb2.Name = "timer_manchelb2";
            this.timer_manchelb2.Size = new System.Drawing.Size(164, 25);
            this.timer_manchelb2.TabIndex = 14;
            this.timer_manchelb2.Text = "timer_manchelb";
            this.timer_manchelb2.Click += new System.EventHandler(this.label1_Click_3);
            // 
            // joueur1_score
            // 
            this.joueur1_score.AutoSize = true;
            this.joueur1_score.BackColor = System.Drawing.SystemColors.ControlDark;
            this.joueur1_score.Location = new System.Drawing.Point(795, 280);
            this.joueur1_score.Name = "joueur1_score";
            this.joueur1_score.Size = new System.Drawing.Size(0, 25);
            this.joueur1_score.TabIndex = 15;
            // 
            // joueur2_score
            // 
            this.joueur2_score.AutoSize = true;
            this.joueur2_score.BackColor = System.Drawing.SystemColors.ControlDark;
            this.joueur2_score.Location = new System.Drawing.Point(813, 409);
            this.joueur2_score.Name = "joueur2_score";
            this.joueur2_score.Size = new System.Drawing.Size(70, 25);
            this.joueur2_score.TabIndex = 16;
            this.joueur2_score.Text = "label2";
            // 
            // timer_partie
            // 
            this.timer_partie.Enabled = true;
            this.timer_partie.Interval = 1000;
            this.timer_partie.Tick += new System.EventHandler(this.timer_partie_Tick);
            // 
            // tourlb
            // 
            this.tourlb.AutoSize = true;
            this.tourlb.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tourlb.Location = new System.Drawing.Point(558, 94);
            this.tourlb.Name = "tourlb";
            this.tourlb.Size = new System.Drawing.Size(0, 25);
            this.tourlb.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Algo_Interface2.Properties.Resources.compressed_letters_in_alphabet_8zqvdx6owk8mzmyy;
            this.ClientSize = new System.Drawing.Size(1528, 908);
            this.Controls.Add(this.tourlb);
            this.Controls.Add(this.joueur2_score);
            this.Controls.Add(this.joueur1_score);
            this.Controls.Add(this.timer_manchelb2);
            this.Controls.Add(this.timer_partielb);
            this.Controls.Add(this.timer_manchelb);
            this.Controls.Add(this.temps_manchetext);
            this.Controls.Add(this.temps_partietext);
            this.Controls.Add(this.temps_manche);
            this.Controls.Add(this.temps_partie);
            this.Controls.Add(this.jlabel2);
            this.Controls.Add(this.jlabel1);
            this.Controls.Add(this.aleatoire);
            this.Controls.Add(this.j2);
            this.Controls.Add(this.j1);
            this.Controls.Add(this.mot);
            this.Controls.Add(this.play_button);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button play_button;
        private System.Windows.Forms.TextBox mot;
        private System.Windows.Forms.TextBox j1;
        private System.Windows.Forms.TextBox j2;
        private System.Windows.Forms.CheckBox aleatoire;
        private System.Windows.Forms.Label jlabel1;
        private System.Windows.Forms.Label jlabel2;
        private System.Windows.Forms.Label temps_partie;
        private System.Windows.Forms.Label temps_manche;
        private System.Windows.Forms.TextBox temps_partietext;
        private System.Windows.Forms.TextBox temps_manchetext;
        private System.Windows.Forms.Timer timer_manche;
        private System.Windows.Forms.Label timer_manchelb;
        private System.Windows.Forms.Label timer_partielb;
        private System.Windows.Forms.Label timer_manchelb2;
        private System.Windows.Forms.Label joueur1_score;
        private System.Windows.Forms.Label joueur2_score;
        private System.Windows.Forms.Timer timer_partie;
        private System.Windows.Forms.Label tourlb;
    }
}

