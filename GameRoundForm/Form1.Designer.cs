using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpaceInvaders
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.lblTimer = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPlayerScore = new System.Windows.Forms.Label();
            this.pnlPlayerBox = new System.Windows.Forms.Panel();
            this.pnlAlienBox = new System.Windows.Forms.Panel();
            this.btnResult = new System.Windows.Forms.Button();
            this.lblVS = new System.Windows.Forms.Label();
            this.lblRoundTitle = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblAlienEnemyDetected = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnGoBack = new System.Windows.Forms.Button();
            this.btLeaderboards = new System.Windows.Forms.Button();
            this.lblPowerups = new System.Windows.Forms.Label();
            this.lblPotion = new System.Windows.Forms.Label();
            this.lblGamble = new System.Windows.Forms.Label();
            this.lblShield1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pbRock = new System.Windows.Forms.PictureBox();
            this.pbPaper = new System.Windows.Forms.PictureBox();
            this.pbScissors = new System.Windows.Forms.PictureBox();
            this.pbPotionPowerup = new System.Windows.Forms.PictureBox();
            this.pbPlayerChoice = new System.Windows.Forms.PictureBox();
            this.pbAlienChoice = new System.Windows.Forms.PictureBox();
            this.pbShield1 = new System.Windows.Forms.PictureBox();
            this.pbAlienPortrait = new System.Windows.Forms.PictureBox();
            this.pbGamble = new System.Windows.Forms.PictureBox();
            this.pnlLeft.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.pnlPlayerBox.SuspendLayout();
            this.pnlAlienBox.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbRock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPaper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbScissors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPotionPowerup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerChoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlienChoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShield1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlienPortrait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGamble)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(25)))), ((int)(((byte)(40)))));
            this.pnlLeft.Controls.Add(this.pbRock);
            this.pnlLeft.Controls.Add(this.pbPaper);
            this.pnlLeft.Controls.Add(this.pbScissors);
            this.pnlLeft.Location = new System.Drawing.Point(35, 45);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(210, 650);
            this.pnlLeft.TabIndex = 0;
            // 
            // pnlCenter
            // 
            this.pnlCenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(16)))), ((int)(((byte)(28)))));
            this.pnlCenter.Controls.Add(this.lblTimer);
            this.pnlCenter.Controls.Add(this.label1);
            this.pnlCenter.Controls.Add(this.lblPlayerScore);
            this.pnlCenter.Controls.Add(this.pnlPlayerBox);
            this.pnlCenter.Controls.Add(this.pnlAlienBox);
            this.pnlCenter.Controls.Add(this.btnResult);
            this.pnlCenter.Controls.Add(this.lblVS);
            this.pnlCenter.Controls.Add(this.lblRoundTitle);
            this.pnlCenter.Location = new System.Drawing.Point(268, 50);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Size = new System.Drawing.Size(720, 480);
            this.pnlCenter.TabIndex = 1;
            // 
            // lblTimer
            // 
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lblTimer.Location = new System.Drawing.Point(274, 89);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(187, 25);
            this.lblTimer.TabIndex = 7;
            this.lblTimer.Text = "TIMER HERE";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.label1.Location = new System.Drawing.Point(530, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Alien Score Here";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPlayerScore
            // 
            this.lblPlayerScore.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPlayerScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lblPlayerScore.Location = new System.Drawing.Point(26, 38);
            this.lblPlayerScore.Name = "lblPlayerScore";
            this.lblPlayerScore.Size = new System.Drawing.Size(187, 25);
            this.lblPlayerScore.TabIndex = 1;
            this.lblPlayerScore.Text = "PlayerScore here";
            this.lblPlayerScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlPlayerBox
            // 
            this.pnlPlayerBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pnlPlayerBox.Controls.Add(this.pbPlayerChoice);
            this.pnlPlayerBox.Location = new System.Drawing.Point(46, 125);
            this.pnlPlayerBox.Name = "pnlPlayerBox";
            this.pnlPlayerBox.Size = new System.Drawing.Size(250, 250);
            this.pnlPlayerBox.TabIndex = 2;
            // 
            // pnlAlienBox
            // 
            this.pnlAlienBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pnlAlienBox.Controls.Add(this.pbAlienChoice);
            this.pnlAlienBox.Location = new System.Drawing.Point(433, 125);
            this.pnlAlienBox.Name = "pnlAlienBox";
            this.pnlAlienBox.Size = new System.Drawing.Size(250, 250);
            this.pnlAlienBox.TabIndex = 4;
            // 
            // btnResult
            // 
            this.btnResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(38)))));
            this.btnResult.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnResult.FlatAppearance.BorderSize = 2;
            this.btnResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResult.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.btnResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnResult.Location = new System.Drawing.Point(110, 395);
            this.btnResult.Name = "btnResult";
            this.btnResult.Size = new System.Drawing.Size(500, 65);
            this.btnResult.TabIndex = 5;
            this.btnResult.Text = "RESULT";
            this.btnResult.UseVisualStyleBackColor = false;
            // 
            // lblVS
            // 
            this.lblVS.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold);
            this.lblVS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblVS.Location = new System.Drawing.Point(289, 200);
            this.lblVS.Name = "lblVS";
            this.lblVS.Size = new System.Drawing.Size(158, 84);
            this.lblVS.TabIndex = 3;
            this.lblVS.Text = "VS";
            this.lblVS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRoundTitle
            // 
            this.lblRoundTitle.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold);
            this.lblRoundTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblRoundTitle.Location = new System.Drawing.Point(46, 9);
            this.lblRoundTitle.Name = "lblRoundTitle";
            this.lblRoundTitle.Size = new System.Drawing.Size(652, 80);
            this.lblRoundTitle.TabIndex = 0;
            this.lblRoundTitle.Text = "ROUND 5";
            this.lblRoundTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(20)))), ((int)(((byte)(34)))));
            this.pnlRight.Controls.Add(this.pbAlienPortrait);
            this.pnlRight.Controls.Add(this.lblAlienEnemyDetected);
            this.pnlRight.Controls.Add(this.btnRestart);
            this.pnlRight.Controls.Add(this.btnGoBack);
            this.pnlRight.Controls.Add(this.btLeaderboards);
            this.pnlRight.Location = new System.Drawing.Point(1015, 45);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(250, 650);
            this.pnlRight.TabIndex = 2;
            // 
            // lblAlienEnemyDetected
            // 
            this.lblAlienEnemyDetected.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAlienEnemyDetected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblAlienEnemyDetected.Location = new System.Drawing.Point(25, 355);
            this.lblAlienEnemyDetected.Name = "lblAlienEnemyDetected";
            this.lblAlienEnemyDetected.Size = new System.Drawing.Size(200, 45);
            this.lblAlienEnemyDetected.TabIndex = 1;
            this.lblAlienEnemyDetected.Text = "Mr. Wiggleton\r\nEnemy Detected";
            this.lblAlienEnemyDetected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAlienEnemyDetected.Click += new System.EventHandler(this.lblAlienEnemyDetected_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(38)))));
            this.btnRestart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnRestart.FlatAppearance.BorderSize = 2;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnRestart.Location = new System.Drawing.Point(40, 430);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(170, 48);
            this.btnRestart.TabIndex = 2;
            this.btnRestart.Text = "RESTART";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // btnGoBack
            // 
            this.btnGoBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(38)))));
            this.btnGoBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnGoBack.FlatAppearance.BorderSize = 2;
            this.btnGoBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGoBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btnGoBack.Location = new System.Drawing.Point(40, 495);
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.Size = new System.Drawing.Size(170, 48);
            this.btnGoBack.TabIndex = 3;
            this.btnGoBack.Text = "GO BACK";
            this.btnGoBack.UseVisualStyleBackColor = false;
            this.btnGoBack.Click += new System.EventHandler(this.btnGoBack_Click);
            // 
            // btLeaderboards
            // 
            this.btLeaderboards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(25)))), ((int)(((byte)(38)))));
            this.btLeaderboards.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btLeaderboards.FlatAppearance.BorderSize = 2;
            this.btLeaderboards.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btLeaderboards.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btLeaderboards.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.btLeaderboards.Location = new System.Drawing.Point(40, 560);
            this.btLeaderboards.Name = "btLeaderboards";
            this.btLeaderboards.Size = new System.Drawing.Size(170, 48);
            this.btLeaderboards.TabIndex = 4;
            this.btLeaderboards.Text = "LEADERBOARDS";
            this.btLeaderboards.UseVisualStyleBackColor = false;
            this.btLeaderboards.Click += new System.EventHandler(this.btLeaderboards_Click);
            // 
            // lblPowerups
            // 
            this.lblPowerups.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPowerups.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblPowerups.Location = new System.Drawing.Point(284, 532);
            this.lblPowerups.Name = "lblPowerups";
            this.lblPowerups.Size = new System.Drawing.Size(720, 25);
            this.lblPowerups.TabIndex = 7;
            this.lblPowerups.Text = "POWERUPS";
            this.lblPowerups.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPotion
            // 
            this.lblPotion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPotion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblPotion.Location = new System.Drawing.Point(354, 692);
            this.lblPotion.Name = "lblPotion";
            this.lblPotion.Size = new System.Drawing.Size(150, 25);
            this.lblPotion.TabIndex = 9;
            this.lblPotion.Text = "POTION";
            this.lblPotion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGamble
            // 
            this.lblGamble.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGamble.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblGamble.Location = new System.Drawing.Point(775, 692);
            this.lblGamble.Name = "lblGamble";
            this.lblGamble.Size = new System.Drawing.Size(150, 25);
            this.lblGamble.TabIndex = 13;
            this.lblGamble.Text = "GAMBLE";
            this.lblGamble.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblShield1
            // 
            this.lblShield1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblShield1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(222)))), ((int)(((byte)(202)))));
            this.lblShield1.Location = new System.Drawing.Point(568, 692);
            this.lblShield1.Name = "lblShield1";
            this.lblShield1.Size = new System.Drawing.Size(150, 25);
            this.lblShield1.TabIndex = 11;
            this.lblShield1.Text = "SHIELD";
            this.lblShield1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbRock
            // 
            this.pbRock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbRock.Image = global::SpaceInvaders.Properties.Resources.rockImage;
            this.pbRock.Location = new System.Drawing.Point(13, 25);
            this.pbRock.Name = "pbRock";
            this.pbRock.Size = new System.Drawing.Size(182, 174);
            this.pbRock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbRock.TabIndex = 0;
            this.pbRock.TabStop = false;
            // 
            // pbPaper
            // 
            this.pbPaper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbPaper.Image = global::SpaceInvaders.Properties.Resources.paperImage;
            this.pbPaper.Location = new System.Drawing.Point(13, 240);
            this.pbPaper.Name = "pbPaper";
            this.pbPaper.Size = new System.Drawing.Size(182, 174);
            this.pbPaper.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPaper.TabIndex = 2;
            this.pbPaper.TabStop = false;
            // 
            // pbScissors
            // 
            this.pbScissors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbScissors.Image = global::SpaceInvaders.Properties.Resources.scissorImage;
            this.pbScissors.Location = new System.Drawing.Point(13, 454);
            this.pbScissors.Name = "pbScissors";
            this.pbScissors.Size = new System.Drawing.Size(182, 174);
            this.pbScissors.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbScissors.TabIndex = 4;
            this.pbScissors.TabStop = false;
            // 
            // pbPotionPowerup
            // 
            this.pbPotionPowerup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbPotionPowerup.Image = global::SpaceInvaders.Properties.Resources.potionImage;
            this.pbPotionPowerup.Location = new System.Drawing.Point(358, 561);
            this.pbPotionPowerup.Name = "pbPotionPowerup";
            this.pbPotionPowerup.Size = new System.Drawing.Size(150, 134);
            this.pbPotionPowerup.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPotionPowerup.TabIndex = 8;
            this.pbPotionPowerup.TabStop = false;
            this.toolTip1.SetToolTip(this.pbPotionPowerup, "Reduces you and the alien's score by 2 points");
            // 
            // pbPlayerChoice
            // 
            this.pbPlayerChoice.Image = global::SpaceInvaders.Properties.Resources.defaultPlayerMove;
            this.pbPlayerChoice.Location = new System.Drawing.Point(15, 15);
            this.pbPlayerChoice.Name = "pbPlayerChoice";
            this.pbPlayerChoice.Size = new System.Drawing.Size(220, 220);
            this.pbPlayerChoice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPlayerChoice.TabIndex = 0;
            this.pbPlayerChoice.TabStop = false;
            // 
            // pbAlienChoice
            // 
            this.pbAlienChoice.Image = global::SpaceInvaders.Properties.Resources.defaultAlienMove;
            this.pbAlienChoice.Location = new System.Drawing.Point(16, 16);
            this.pbAlienChoice.Name = "pbAlienChoice";
            this.pbAlienChoice.Size = new System.Drawing.Size(220, 220);
            this.pbAlienChoice.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAlienChoice.TabIndex = 0;
            this.pbAlienChoice.TabStop = false;
            // 
            // pbShield1
            // 
            this.pbShield1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbShield1.Image = global::SpaceInvaders.Properties.Resources.shieldImage;
            this.pbShield1.Location = new System.Drawing.Point(568, 561);
            this.pbShield1.Name = "pbShield1";
            this.pbShield1.Size = new System.Drawing.Size(150, 134);
            this.pbShield1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbShield1.TabIndex = 10;
            this.pbShield1.TabStop = false;
            this.toolTip1.SetToolTip(this.pbShield1, "negates round result");
            // 
            // pbAlienPortrait
            // 
            this.pbAlienPortrait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbAlienPortrait.Location = new System.Drawing.Point(25, 25);
            this.pbAlienPortrait.Name = "pbAlienPortrait";
            this.pbAlienPortrait.Size = new System.Drawing.Size(200, 315);
            this.pbAlienPortrait.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAlienPortrait.TabIndex = 0;
            this.pbAlienPortrait.TabStop = false;
            // 
            // pbGamble
            // 
            this.pbGamble.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(18)))), ((int)(((byte)(30)))));
            this.pbGamble.Image = global::SpaceInvaders.Properties.Resources.gambleImage;
            this.pbGamble.Location = new System.Drawing.Point(775, 561);
            this.pbGamble.Name = "pbGamble";
            this.pbGamble.Size = new System.Drawing.Size(150, 134);
            this.pbGamble.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGamble.TabIndex = 12;
            this.pbGamble.TabStop = false;
            this.toolTip1.SetToolTip(this.pbGamble, "gain 2 points when u win lose 2 when you lose");
            // ✅ FIX: wire to real powerup click
            this.pbGamble.Click += new System.EventHandler(this.pbGamble_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(10)))), ((int)(((byte)(18)))));
            this.ClientSize = new System.Drawing.Size(1300, 750);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pbPotionPowerup);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pbShield1);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.lblPotion);
            this.Controls.Add(this.pbGamble);
            this.Controls.Add(this.lblGamble);
            this.Controls.Add(this.lblShield1);
            this.Controls.Add(this.lblPowerups);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GameRoundForm";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.pnlPlayerBox.ResumeLayout(false);
            this.pnlAlienBox.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbRock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPaper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbScissors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPotionPowerup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerChoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlienChoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbShield1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbAlienPortrait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGamble)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.Panel pnlRight;

        private System.Windows.Forms.PictureBox pbRock;
        private System.Windows.Forms.PictureBox pbPaper;
        private System.Windows.Forms.PictureBox pbScissors;

        private System.Windows.Forms.Label lblRoundTitle;
        private System.Windows.Forms.Label lblPlayerScore;
        private System.Windows.Forms.Panel pnlPlayerBox;
        private System.Windows.Forms.PictureBox pbPlayerChoice;
        private System.Windows.Forms.Label lblVS;
        private System.Windows.Forms.Panel pnlAlienBox;
        private System.Windows.Forms.PictureBox pbAlienChoice;
        private System.Windows.Forms.Button btnResult;

        private System.Windows.Forms.PictureBox pbAlienPortrait;
        private System.Windows.Forms.Label lblAlienEnemyDetected;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnGoBack;
        private System.Windows.Forms.Button btLeaderboards;
        private System.Windows.Forms.Label lblPowerups;
        private System.Windows.Forms.PictureBox pbPotionPowerup;
        private System.Windows.Forms.PictureBox pbShield1;
        private System.Windows.Forms.Label lblPotion;
        private System.Windows.Forms.Label lblGamble;
        private System.Windows.Forms.PictureBox pbGamble;
        private System.Windows.Forms.Label lblShield1;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}