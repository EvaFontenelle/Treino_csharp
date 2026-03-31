namespace Treino_csharp
{
    partial class FrmMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            AoLeitePanel = new Panel();
            AoLeitePreco = new Label();
            lblAoLeite = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            AoLeitePanel.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Design_sem_nome;
            pictureBox1.Location = new Point(253, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(311, 111);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(18, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(290, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // AoLeitePanel
            // 
            AoLeitePanel.BorderStyle = BorderStyle.Fixed3D;
            AoLeitePanel.Controls.Add(AoLeitePreco);
            AoLeitePanel.Controls.Add(lblAoLeite);
            AoLeitePanel.Controls.Add(pictureBox2);
            AoLeitePanel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AoLeitePanel.ForeColor = SystemColors.ActiveCaptionText;
            AoLeitePanel.Location = new Point(27, 139);
            AoLeitePanel.Name = "AoLeitePanel";
            AoLeitePanel.Size = new Size(324, 299);
            AoLeitePanel.TabIndex = 2;
            // 
            // AoLeitePreco
            // 
            AoLeitePreco.AutoSize = true;
            AoLeitePreco.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AoLeitePreco.ForeColor = SystemColors.ButtonHighlight;
            AoLeitePreco.Location = new Point(75, 251);
            AoLeitePreco.Name = "AoLeitePreco";
            AoLeitePreco.Size = new Size(175, 37);
            AoLeitePreco.TabIndex = 3;
            AoLeitePreco.Text = "Preço: 30,00";
            // 
            // lblAoLeite
            // 
            lblAoLeite.AutoSize = true;
            lblAoLeite.Font = new Font("Segoe UI", 10F);
            lblAoLeite.ForeColor = SystemColors.ButtonHighlight;
            lblAoLeite.Location = new Point(18, 128);
            lblAoLeite.Name = "lblAoLeite";
            lblAoLeite.Size = new Size(260, 76);
            lblAoLeite.TabIndex = 2;
            lblAoLeite.Text = "Um chocolate ao leite tradicional único e \r\nexclusivo com um sabor indescritível, \r\num doce sonho comestível desejado por \r\ntodos. ";
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumVioletRed;
            ClientSize = new Size(800, 450);
            Controls.Add(AoLeitePanel);
            Controls.Add(pictureBox1);
            Name = "FrmMenu";
            Text = "Frm Treino_csharp Menu";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            AoLeitePanel.ResumeLayout(false);
            AoLeitePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Panel AoLeitePanel;
        private Label lblAoLeite;
        private Label AoLeitePreco;
    }
}
