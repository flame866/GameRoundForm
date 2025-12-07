using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SpaceInvaders
{
  public partial class Form1 : Form
    {
        // ================== HUD THEME ==================
        private readonly Color hudBorderColor = Color.FromArgb(67, 222, 202);
        private readonly Color hudHoverTint = Color.FromArgb(14, 30, 46);
        private readonly Color hudPressTint = Color.FromArgb(18, 40, 58);

        // Button disabled theme
        private readonly Color hudButtonBack = Color.FromArgb(10, 25, 38);
        private readonly Color hudButtonFore = Color.FromArgb(67, 222, 202);
        private readonly Color hudButtonDisabledBack = Color.FromArgb(6, 12, 20);
        private readonly Color hudButtonDisabledFore = Color.FromArgb(90, 150, 150);
        private readonly Color hudButtonDisabledBorder = Color.FromArgb(35, 130, 125);

        // ================== DEFAULT MOVE IMAGES ==================
        private readonly Image defaultPlayerMoveImg = SpaceInvaders.Properties.Resources.defaultPlayerMove;
        private readonly Image defaultAlienMoveImg = SpaceInvaders.Properties.Resources.defaultAlienMove; // ✅ FIX typo + namespace

        // ================== ALIEN PORTRAITS (a1..a6) ==================
        private readonly Image[] alienPortraits =
        {
            SpaceInvaders.Properties.Resources.a1,
            SpaceInvaders.Properties.Resources.a2,
            SpaceInvaders.Properties.Resources.a3,
            SpaceInvaders.Properties.Resources.a4,
            SpaceInvaders.Properties.Resources.a5,
            SpaceInvaders.Properties.Resources.a6
        };

        // ================== GAME STATE ==================
        private bool powerUpUsed = false;

        private int potionCount = 1;
        private int shieldCount = 1;
        private int gambleCount = 1;

        private bool potionUsed;
        private bool shieldUsed;
        private bool gambleUsed;

        private int shieldQueuedRound = -1;

        private bool immuneNextRound = false;
        private bool gambleActiveThisRound = false;
        private bool roundResolving = false;

        private int rounds = 1000;
        private int countRound = 1;

        private int timerPerRound = 5;
        private bool gameOver = false;

        private readonly string[] ComputerChoiceList = { "rock", "paper", "scissor" };
        private readonly Random rnd = new Random();

        private string CompChoice = "none";
        private string PlayerChoice = "none";

        private int playerScore = 0;
        private int computerScore = 0;

        private Timer CountDownTimer;

        // ================== NEXT ROUND COUNTDOWN ==================
        private Timer NextRoundTimer;
        private int nextRoundCountdown = 5;
        private bool nextRoundActive = false;

        // ================== POWERUP VISUAL STATE ==================
        private Color pbPotionOriginalBackColor;
        private BorderStyle pbPotionOriginalBorderStyle;
        private Size pbPotionOriginalSize;
        private Point pbPotionOriginalLocation;
        private Image pbPotionOriginalImage;
        private bool pbPotionPressed = false;
        private bool pbPotionHovered = false;
        private bool potionExpired = false;

        private Color pbShieldOriginalBackColor;
        private BorderStyle pbShieldOriginalBorderStyle;
        private Size pbShieldOriginalSize;
        private Point pbShieldOriginalLocation;
        private Image pbShieldOriginalImage;
        private bool pbShieldPressed = false;
        private bool pbShieldHovered = false;
        private bool shieldExpired = false;

        private Color pbGambleOriginalBackColor;
        private BorderStyle pbGambleOriginalBorderStyle;
        private Size pbGambleOriginalSize;
        private Point pbGambleOriginalLocation;
        private Image pbGambleOriginalImage;
        private bool pbGamblePressed = false;
        private bool pbGambleHovered = false;
        private bool gambleExpired = false;

        // ================== RPS VISUAL STATE ==================
        private Size pbRockOriginalSize;
        private Point pbRockOriginalLocation;
        private Size pbPaperOriginalSize;
        private Point pbPaperOriginalLocation;
        private Size pbScissorsOriginalSize;
        private Point pbScissorsOriginalLocation;

        private bool pbRockHovered, pbPaperHovered, pbScissorsHovered;
        private bool pbRockPressed, pbPaperPressed, pbScissorsPressed;

        // ================== ROUND OUTCOME ==================
        private enum RoundOutcome { AlienWin, PlayerWin, Draw, NoMove }

        public Form1()
        {
            InitializeComponent();

            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);

            // ===== Rounded + clean borders for panels =====
            pnlLeft.Paint += HudPanel_PaintBorder;
            pnlCenter.Paint += HudPanel_PaintBorder;
            pnlRight.Paint += HudPanel_PaintBorder;
            pnlPlayerBox.Paint += HudPanel_PaintBorder;
            pnlAlienBox.Paint += HudPanel_PaintBorder;

            // ===== Glow borders for picture boxes =====
            pbRock.Paint += PictureBox_PaintGlow;
            pbPaper.Paint += PictureBox_PaintGlow;
            pbScissors.Paint += PictureBox_PaintGlow;
            pbPotionPowerup.Paint += PictureBox_PaintGlow;
            pbShield1.Paint += PictureBox_PaintGlow;
            pbGamble.Paint += PictureBox_PaintGlow;

            // ✅ add same glow to alien portrait
            pbAlienPortrait.Paint += PictureBox_PaintGlow;

            // ===== clicks for choices =====
            pbRock.Cursor = Cursors.Hand;
            pbPaper.Cursor = Cursors.Hand;
            pbScissors.Cursor = Cursors.Hand;

            pbRock.Click += (s, e) => SetPlayerChoice("rock");
            pbPaper.Click += (s, e) => SetPlayerChoice("paper");
            pbScissors.Click += (s, e) => SetPlayerChoice("scissor");

            // ===== interactive hover for RPS =====
            pbRock.MouseEnter += (s, e) => { pbRockHovered = true; ApplyRpsVisualState(); };
            pbRock.MouseLeave += (s, e) => { pbRockHovered = false; pbRockPressed = false; ApplyRpsVisualState(); };
            pbRock.MouseDown += (s, e) => { pbRockPressed = true; ApplyRpsVisualState(); };
            pbRock.MouseUp += (s, e) => { pbRockPressed = false; ApplyRpsVisualState(); };

            pbPaper.MouseEnter += (s, e) => { pbPaperHovered = true; ApplyRpsVisualState(); };
            pbPaper.MouseLeave += (s, e) => { pbPaperHovered = false; pbPaperPressed = false; ApplyRpsVisualState(); };
            pbPaper.MouseDown += (s, e) => { pbPaperPressed = true; ApplyRpsVisualState(); };
            pbPaper.MouseUp += (s, e) => { pbPaperPressed = false; ApplyRpsVisualState(); };

            pbScissors.MouseEnter += (s, e) => { pbScissorsHovered = true; ApplyRpsVisualState(); };
            pbScissors.MouseLeave += (s, e) => { pbScissorsHovered = false; pbScissorsPressed = false; ApplyRpsVisualState(); };
            pbScissors.MouseDown += (s, e) => { pbScissorsPressed = true; ApplyRpsVisualState(); };
            pbScissors.MouseUp += (s, e) => { pbScissorsPressed = false; ApplyRpsVisualState(); };

            // ===== powerup events =====
            pbPotionPowerup.Cursor = Cursors.Hand;
            pbShield1.Cursor = Cursors.Hand;
            pbGamble.Cursor = Cursors.Hand;

            pbPotionPowerup.Click += pbPotionPowerup_Click;
            pbShield1.Click += pbShield1_Click;
            pbGamble.Click += pbGamble_Click; // ✅ real handler

            pbPotionPowerup.MouseEnter += pbPotion_MouseEnter;
            pbPotionPowerup.MouseLeave += pbPotion_MouseLeave;
            pbPotionPowerup.MouseDown += pbPotion_MouseDown;
            pbPotionPowerup.MouseUp += pbPotion_MouseUp;
            pbPotionPowerup.EnabledChanged += pbPotion_EnabledChanged;

            pbShield1.MouseEnter += pbShield_MouseEnter;
            pbShield1.MouseLeave += pbShield_MouseLeave;
            pbShield1.MouseDown += pbShield_MouseDown;
            pbShield1.MouseUp += pbShield_MouseUp;
            pbShield1.EnabledChanged += pbShield_EnabledChanged;

            pbGamble.MouseEnter += pbGamble_MouseEnter;
            pbGamble.MouseLeave += pbGamble_MouseLeave;
            pbGamble.MouseDown += pbGamble_MouseDown;
            pbGamble.MouseUp += pbGamble_MouseUp;
            pbGamble.EnabledChanged += pbGamble_EnabledChanged;

            // ===== buttons =====
            SetupHudButton(btnRestart);
            SetupHudButton(btnGoBack);
            SetupHudButton(btLeaderboards);

            ApplyResultLabelMode();

            // ===== re-apply rounding on resize =====
            Resize += (s, e) => ApplyRoundedRegions();
            pnlLeft.Resize += (s, e) => { RoundPanel(pnlLeft, 18); pnlLeft.Invalidate(); };
            pnlCenter.Resize += (s, e) => { RoundPanel(pnlCenter, 18); pnlCenter.Invalidate(); };
            pnlRight.Resize += (s, e) => { RoundPanel(pnlRight, 18); pnlRight.Invalidate(); };
            pnlPlayerBox.Resize += (s, e) => { RoundPanel(pnlPlayerBox, 12); pnlPlayerBox.Invalidate(); };
            pnlAlienBox.Resize += (s, e) => { RoundPanel(pnlAlienBox, 12); pnlAlienBox.Invalidate(); };
        }

        // ================== RESULT BUTTON -> LABEL MODE ==================
        private void ApplyResultLabelMode()
        {
            btnResult.FlatStyle = FlatStyle.Flat;
            btnResult.FlatAppearance.BorderSize = 0;
            btnResult.UseVisualStyleBackColor = false;
            btnResult.TabStop = false;
            btnResult.Cursor = Cursors.Default;
            btnResult.Enabled = false;

            btnResult.Paint -= BtnResult_Paint;
            btnResult.Paint += BtnResult_Paint;

            btnResult.TextChanged += (s, e) => btnResult.Invalidate();
            btnResult.EnabledChanged += (s, e) => btnResult.Invalidate();
            btnResult.SizeChanged += (s, e) => btnResult.Invalidate();
        }

        private void BtnResult_Paint(object sender, PaintEventArgs e)
        {
            var b = btnResult;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(1, 1, b.Width - 3, b.Height - 3);

            using (SolidBrush bg = new SolidBrush(hudButtonBack))
            using (Pen border = new Pen(hudBorderColor, 2))
            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                e.Graphics.FillRectangle(bg, rect);
                e.Graphics.DrawRectangle(border, rect);

                using (SolidBrush textBrush = new SolidBrush(hudBorderColor))
                {
                    e.Graphics.DrawString(b.Text, b.Font, textBrush, rect, sf);
                }
            }
        }

        // ================== HUD BUTTON STYLING ==================
        private void SetupHudButton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = hudBorderColor;
            b.BackColor = hudButtonBack;
            b.ForeColor = hudButtonFore;
            b.Cursor = Cursors.Hand;

            b.EnabledChanged += (s, e) => ApplyHudButtonEnabledState(b);

            b.MouseEnter += (s, e) => { if (b.Enabled) b.BackColor = hudHoverTint; };
            b.MouseLeave += (s, e) => { if (b.Enabled) b.BackColor = hudButtonBack; };
            b.MouseDown += (s, e) => { if (b.Enabled) b.BackColor = hudPressTint; };
            b.MouseUp += (s, e) => { if (b.Enabled) b.BackColor = hudHoverTint; };

            ApplyHudButtonEnabledState(b);
        }

        private void ApplyHudButtonEnabledState(Button b)
        {
            if (!b.Enabled)
            {
                b.BackColor = hudButtonDisabledBack;
                b.ForeColor = hudButtonDisabledFore;
                b.FlatAppearance.BorderColor = hudButtonDisabledBorder;
            }
            else
            {
                b.BackColor = hudButtonBack;
                b.ForeColor = hudButtonFore;
                b.FlatAppearance.BorderColor = hudBorderColor;
            }
        }

        // ================== HUD DRAWING ==================
        private void ApplyRoundedRegions()
        {
            RoundPanel(pnlLeft, 18);
            RoundPanel(pnlCenter, 18);
            RoundPanel(pnlRight, 18);
            RoundPanel(pnlPlayerBox, 12);
            RoundPanel(pnlAlienBox, 12);

            pnlLeft.Invalidate();
            pnlCenter.Invalidate();
            pnlRight.Invalidate();
            pnlPlayerBox.Invalidate();
            pnlAlienBox.Invalidate();
        }

        private void RoundPanel(Panel p, int radius)
        {
            if (p.Width <= 0 || p.Height <= 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = radius * 2;

                path.StartFigure();
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(p.Width - d, 0, d, d, 270, 90);
                path.AddArc(p.Width - d, p.Height - d, d, d, 0, 90);
                path.AddArc(0, p.Height - d, d, d, 90, 90);
                path.CloseFigure();

                p.Region = new Region(path);
            }
        }

        private void HudPanel_PaintBorder(object sender, PaintEventArgs e)
        {
            if (sender is Panel p)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int radius = (p == pnlPlayerBox || p == pnlAlienBox) ? 12 : 18;

                using (GraphicsPath path = GetRoundRectPath(
                    new Rectangle(1, 1, p.Width - 3, p.Height - 3),
                    radius))
                using (Pen pen = new Pen(hudBorderColor, 2))
                {
                    pen.Alignment = PenAlignment.Inset;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void PictureBox_PaintGlow(object sender, PaintEventArgs e)
        {
            if (sender is PictureBox pb)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rOuter = new Rectangle(1, 1, pb.Width - 3, pb.Height - 3);
                Rectangle rInner = new Rectangle(3, 3, pb.Width - 7, pb.Height - 7);

                using (Pen glow = new Pen(Color.FromArgb(90, hudBorderColor), 5))
                using (Pen core = new Pen(hudBorderColor, 2))
                {
                    glow.Alignment = PenAlignment.Inset;
                    core.Alignment = PenAlignment.Inset;

                    e.Graphics.DrawRectangle(glow, rOuter);
                    e.Graphics.DrawRectangle(core, rInner);
                }
            }
        }

        private GraphicsPath GetRoundRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        // ================== FORM LOAD ==================
        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyRoundedRegions();

            lblRoundTitle.Text = $"ROUND {countRound}";
            lblPlayerScore.Text = $"Player: {playerScore}";
            label1.Text = $"Alien: {computerScore}";
            btnResult.Text = "RESULT";
            lblTimer.Text = timerPerRound.ToString();

            // save RPS originals
            pbRockOriginalSize = pbRock.Size;
            pbRockOriginalLocation = pbRock.Location;
            pbPaperOriginalSize = pbPaper.Size;
            pbPaperOriginalLocation = pbPaper.Location;
            pbScissorsOriginalSize = pbScissors.Size;
            pbScissorsOriginalLocation = pbScissors.Location;

            // save powerup originals
            pbPotionOriginalBackColor = pbPotionPowerup.BackColor;
            pbPotionOriginalBorderStyle = pbPotionPowerup.BorderStyle;
            pbPotionOriginalSize = pbPotionPowerup.Size;
            pbPotionOriginalLocation = pbPotionPowerup.Location;
            pbPotionOriginalImage = pbPotionPowerup.Image;

            pbShieldOriginalBackColor = pbShield1.BackColor;
            pbShieldOriginalBorderStyle = pbShield1.BorderStyle;
            pbShieldOriginalSize = pbShield1.Size;
            pbShieldOriginalLocation = pbShield1.Location;
            pbShieldOriginalImage = pbShield1.Image;

            pbGambleOriginalBackColor = pbGamble.BackColor;
            pbGambleOriginalBorderStyle = pbGamble.BorderStyle;
            pbGambleOriginalSize = pbGamble.Size;
            pbGambleOriginalLocation = pbGamble.Location;
            pbGambleOriginalImage = pbGamble.Image;

            pbPotionPowerup.BorderStyle = BorderStyle.None;
            pbShield1.BorderStyle = BorderStyle.None;
            pbGamble.BorderStyle = BorderStyle.None;

            ApplyRpsVisualState();

            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();
            RefreshPotionGambleGate();

            // default "waiting" state at match start
            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            // ✅ random alien at match start
            PickRandomAlienPortrait();

            // round timer
            CountDownTimer = new Timer();
            CountDownTimer.Interval = 1000;
            CountDownTimer.Tick += CountDownTimer_Tick;
            CountDownTimer.Start();

            // next round timer
            NextRoundTimer = new Timer();
            NextRoundTimer.Interval = 1000;
            NextRoundTimer.Tick += NextRoundTimer_Tick;
        }

        // ================== RANDOM ALIEN PORTRAIT ==================
        private void PickRandomAlienPortrait()
        {
            if (alienPortraits == null || alienPortraits.Length == 0) return;
            pbAlienPortrait.Image = alienPortraits[rnd.Next(0, alienPortraits.Length)];
            pbAlienPortrait.Invalidate();
        }

        // ================== RPS VISUALS ==================
        private void ApplyRpsVisualState()
        {
            ApplySingleRps(pbRock, pbRockOriginalSize, pbRockOriginalLocation, pbRockHovered, pbRockPressed);
            ApplySingleRps(pbPaper, pbPaperOriginalSize, pbPaperOriginalLocation, pbPaperHovered, pbPaperPressed);
            ApplySingleRps(pbScissors, pbScissorsOriginalSize, pbScissorsOriginalLocation, pbScissorsHovered, pbScissorsPressed);
        }

        private void ApplySingleRps(PictureBox pb, Size originalSize, Point originalLoc, bool hovered, bool pressed)
        {
            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(20, 20, 20);
                pb.Size = originalSize;
                pb.Location = originalLoc;
                return;
            }

            pb.BackColor = Color.FromArgb(8, 18, 30);
            pb.Size = originalSize;
            pb.Location = originalLoc;

            if (hovered)
            {
                int pop = 6;
                pb.Size = new Size(originalSize.Width + pop, originalSize.Height + pop);
                pb.Location = new Point(originalLoc.X - pop / 2, originalLoc.Y - pop / 2);
                pb.BackColor = hudHoverTint;
            }

            if (pressed)
            {
                int push = 2;
                pb.Size = new Size(pb.Size.Width - push, pb.Size.Height - push);
                pb.Location = new Point(pb.Location.X + push / 2, pb.Location.Y + push / 2);
                pb.BackColor = hudPressTint;
            }

            pb.Invalidate();
        }

        // ================== PLAYER INPUT ==================
        private void SetPlayerChoice(string choice)
        {
            if (gameOver || roundResolving || nextRoundActive) return;

            PlayerChoice = choice;

            switch (choice)
            {
                case "rock": pbPlayerChoice.Image = pbRock.Image; break;
                case "paper": pbPlayerChoice.Image = pbPaper.Image; break;
                case "scissor": pbPlayerChoice.Image = pbScissors.Image; break;
            }
        }

        // ================== TIMER / ROUND ==================
        private void CountDownTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver || nextRoundActive) return;

            timerPerRound--;
            lblTimer.Text = timerPerRound.ToString();

            if (!powerUpUsed && timerPerRound == 3)
            {
                if (!potionUsed)
                {
                    potionExpired = true;
                    pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                    pbPotionPowerup.Enabled = false;
                    ApplyPotionVisualState();
                }

                if (!shieldUsed)
                {
                    shieldExpired = true;
                    pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
                    pbShield1.Enabled = false;
                    ApplyShieldVisualState();
                }

                if (!gambleUsed)
                {
                    gambleExpired = true;
                    pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                    pbGamble.Enabled = false;
                    ApplyGambleVisualState();
                }
            }

            if (timerPerRound <= 0)
            {
                CountDownTimer.Stop();

                // hard lock everything instantly
                roundResolving = true;

                pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = false;
                pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = false;

                CompChoice = ComputerChoiceList[rnd.Next(0, ComputerChoiceList.Length)];

                switch (CompChoice)
                {
                    case "rock": pbAlienChoice.Image = pbRock.Image; break;
                    case "paper": pbAlienChoice.Image = pbPaper.Image; break;
                    case "scissor": pbAlienChoice.Image = pbScissors.Image; break;
                }

                CheckGame();
            }
        }

        // ================== NEXT ROUND TIMER ==================
        private void StartNextRoundCountdown()
        {
            nextRoundActive = true;
            nextRoundCountdown = 5;

            lblTimer.Text = $"Next round starts in {nextRoundCountdown}";

            NextRoundTimer.Stop();
            NextRoundTimer.Start();
        }

        private void NextRoundTimer_Tick(object sender, EventArgs e)
        {
            if (!nextRoundActive) return;

            nextRoundCountdown--;
            if (nextRoundCountdown > 0)
            {
                lblTimer.Text = $"Next round starts in {nextRoundCountdown}";
                return;
            }

            NextRoundTimer.Stop();
            nextRoundActive = false;

            countRound++;
            lblRoundTitle.Text = $"ROUND {countRound}";

            StartNextRound();
        }

        // ================== OUTCOME HELPER ==================
        private RoundOutcome GetOutcome()
        {
            if (PlayerChoice == "none")
                return RoundOutcome.NoMove;

            if (
                (PlayerChoice == "rock" && CompChoice == "paper") ||
                (PlayerChoice == "scissor" && CompChoice == "rock") ||
                (PlayerChoice == "paper" && CompChoice == "scissor")
            )
                return RoundOutcome.AlienWin;

            if (
                (PlayerChoice == "paper" && CompChoice == "rock") ||
                (PlayerChoice == "scissor" && CompChoice == "paper") ||
                (PlayerChoice == "rock" && CompChoice == "scissor")
            )
                return RoundOutcome.PlayerWin;

            return RoundOutcome.Draw;
        }

        private void CheckGame()
        {
            int playerDelta = 0;
            int alienDelta = 0;
            string roundText = "";

            RoundOutcome outcome = GetOutcome();

            switch (outcome)
            {
                case RoundOutcome.NoMove:
                    alienDelta = 1;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    roundText = "Alien Wins (No Move)";
                    break;

                case RoundOutcome.AlienWin:
                    alienDelta = 1;
                    if (gambleActiveThisRound) playerDelta -= 2;
                    roundText = "Alien Wins";
                    break;

                case RoundOutcome.PlayerWin:
                    playerDelta += (gambleActiveThisRound ? 2 : 1);
                    roundText = "Player Wins";
                    break;

                case RoundOutcome.Draw:
                    roundText = "Draw";
                    break;
            }

            bool alienWouldScorePoint = (alienDelta > 0);

            bool shieldActiveThisRound = (countRound == shieldQueuedRound);
            if (shieldActiveThisRound)
            {
                shieldQueuedRound = -1;

                if (alienWouldScorePoint)
                {
                    alienDelta = 0;
                    playerDelta = 0;
                    roundText = "Shield Active — Alien Blocked";
                }
                else
                {
                    roundText = "Shield Wasted";
                }
            }

            if (immuneNextRound)
            {
                if (alienWouldScorePoint)
                {
                    alienDelta = 0;
                    playerDelta = 0;
                    roundText = "IMMUNE! Alien Attack Blocked";
                }
                immuneNextRound = false;
            }

            playerScore += playerDelta;
            computerScore += alienDelta;

            if (alienDelta > 0)
                immuneNextRound = true;

            btnResult.Text = roundText;
            gambleActiveThisRound = false;

            rounds--;
            UpdateScoresUI();

            EndMatchByScore();
            RefreshPotionGambleGate();

            if (!gameOver)
                StartNextRoundCountdown();
        }

        private void StartNextRound()
        {
            if (gameOver) return;

            roundResolving = false;

            if (shieldQueuedRound != -1 && shieldQueuedRound != countRound)
                shieldQueuedRound = -1;

            powerUpUsed = false;
            gambleActiveThisRound = false;

            PlayerChoice = "none";
            CompChoice = "none";

            timerPerRound = 5;
            lblTimer.Text = timerPerRound.ToString();

            // show default icons while counting down / waiting for moves
            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            // ✅ new alien each round
            PickRandomAlienPortrait();

            pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = true;

            if (potionUsed)
            {
                potionExpired = true;
                pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                pbPotionPowerup.Enabled = false;
            }
            else
            {
                potionExpired = false;
                pbPotionPowerup.Enabled = true;
                pbPotionPowerup.Image = pbPotionOriginalImage;
                pbPotionPressed = pbPotionHovered = false;
            }

            if (shieldUsed)
            {
                shieldExpired = true;
                pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
                pbShield1.Enabled = false;
            }
            else
            {
                shieldExpired = false;
                pbShield1.Enabled = true;
                pbShield1.Image = pbShieldOriginalImage;
                pbShieldPressed = pbShieldHovered = false;
            }

            if (gambleUsed)
            {
                gambleExpired = true;
                pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                pbGamble.Enabled = false;
            }
            else
            {
                gambleExpired = false;
                pbGamble.Enabled = true;
                pbGamble.Image = pbGambleOriginalImage;
                pbGamblePressed = pbGambleHovered = false;
            }

            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();
            RefreshPotionGambleGate();

            CountDownTimer.Start();
        }

        private void UpdateScoresUI()
        {
            lblPlayerScore.Text = $"Player: {playerScore}";
            label1.Text = $"Alien: {computerScore}";
        }

        private void EndMatchByScore()
        {
            if (computerScore >= 5 || playerScore >= 5)
            {
                gameOver = true;
                CountDownTimer.Stop();
                NextRoundTimer.Stop();
                nextRoundActive = false;

                pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = false;
                pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = false;

                if (playerScore > computerScore) btnResult.Text = "MATCH OVER — YOU WIN!";
                else if (computerScore > playerScore) btnResult.Text = "MATCH OVER — ALIEN WINS!";
                else btnResult.Text = "MATCH OVER — IT'S A TIE!";
            }
        }

        // ================== POWERUP GATES ==================
        private void RefreshPotionGambleGate()
        {
            bool potionGateOpen = (playerScore >= 2 && computerScore >= 2);
            bool gambleGateOpen = (playerScore >= 2);

            if (!potionUsed)
            {
                if (!potionGateOpen)
                {
                    pbPotionPowerup.Enabled = false;
                    pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                }
                else if (!potionExpired && !powerUpUsed)
                {
                    pbPotionPowerup.Enabled = true;
                    pbPotionPowerup.Image = pbPotionOriginalImage;
                }
                ApplyPotionVisualState();
            }

            if (!gambleUsed)
            {
                if (!gambleGateOpen)
                {
                    pbGamble.Enabled = false;
                    pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                }
                else if (!gambleExpired && !powerUpUsed)
                {
                    pbGamble.Enabled = true;
                    pbGamble.Image = pbGambleOriginalImage;
                }
                ApplyGambleVisualState();
            }
        }

        private bool CanUsePowerup(PictureBox pb)
        {
            if (gameOver) return false;
            if (roundResolving) return false;
            if (nextRoundActive) return false;
            if (timerPerRound <= 0) return false;
            if (!pb.Enabled) return false;
            if (powerUpUsed) return false;
            return true;
        }

        // ================== POWERUPS ==================
        private void pbPotionPowerup_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbPotionPowerup) || potionCount <= 0) return;

            potionExpired = true;
            pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
            pbPotionPowerup.Enabled = false;

            potionUsed = true;
            powerUpUsed = true;
            potionCount--;

            playerScore -= 2;
            computerScore -= 2;

            UpdateScoresUI();
            DisableOtherPowerups(pbPotionPowerup);

            ApplyPotionVisualState();
            RefreshPotionGambleGate();
        }

        private void pbShield1_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbShield1) || shieldCount <= 0) return;

            shieldExpired = true;
            pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
            pbShield1.Enabled = false;

            shieldUsed = true;
            powerUpUsed = true;
            shieldCount--;

            shieldQueuedRound = countRound + 1;

            DisableOtherPowerups(pbShield1);
            ApplyShieldVisualState();
        }

        private void pbGamble_Click(object sender, EventArgs e)
        {
            if (!CanUsePowerup(pbGamble) || gambleCount <= 0) return;

            gambleExpired = true;
            pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
            pbGamble.Enabled = false;

            gambleUsed = true;
            powerUpUsed = true;
            gambleCount--;

            gambleActiveThisRound = true;

            DisableOtherPowerups(pbGamble);

            ApplyGambleVisualState();
            RefreshPotionGambleGate();
        }

        private void DisableOtherPowerups(PictureBox usedOne)
        {
            if (usedOne != pbPotionPowerup && !potionUsed)
            {
                potionExpired = true;
                pbPotionPowerup.Image = SetOpacity(pbPotionOriginalImage, 0.4f);
                pbPotionPowerup.Enabled = false;
                ApplyPotionVisualState();
            }
            if (usedOne != pbShield1 && !shieldUsed)
            {
                shieldExpired = true;
                pbShield1.Image = SetOpacity(pbShieldOriginalImage, 0.4f);
                pbShield1.Enabled = false;
                ApplyShieldVisualState();
            }
            if (usedOne != pbGamble && !gambleUsed)
            {
                gambleExpired = true;
                pbGamble.Image = SetOpacity(pbGambleOriginalImage, 0.4f);
                pbGamble.Enabled = false;
                ApplyGambleVisualState();
            }
        }

        // ================== IMAGE OPACITY ==================
        private Image SetOpacity(Image image, float opacity)
        {
            if (image == null) return null;

            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var ia = new System.Drawing.Imaging.ImageAttributes())
            {
                var cm = new System.Drawing.Imaging.ColorMatrix();
                cm.Matrix33 = opacity;
                ia.SetColorMatrix(cm);

                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
            }
            return bmp;
        }

        // ================== POWERUP HOVER/PRESS VISUALS ==================
        private void pbPotion_MouseEnter(object sender, EventArgs e) { pbPotionHovered = true; ApplyPotionVisualState(); }
        private void pbPotion_MouseLeave(object sender, EventArgs e) { pbPotionHovered = false; pbPotionPressed = false; ApplyPotionVisualState(); }
        private void pbPotion_MouseDown(object sender, MouseEventArgs e) { if (!pbPotionPowerup.Enabled) return; pbPotionPressed = true; ApplyPotionVisualState(); }
        private void pbPotion_MouseUp(object sender, MouseEventArgs e) { if (!pbPotionPowerup.Enabled) return; pbPotionPressed = false; ApplyPotionVisualState(); }
        private void pbPotion_EnabledChanged(object sender, EventArgs e) { pbPotionHovered = false; pbPotionPressed = false; ApplyPotionVisualState(); }

        private void ApplyPotionVisualState()
        {
            var pb = pbPotionPowerup;

            pb.Size = pbPotionOriginalSize;
            pb.Location = pbPotionOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbPotionOriginalBackColor;
            if (pbPotionHovered) pb.BackColor = hudHoverTint;
            if (pbPotionPressed) pb.BackColor = hudPressTint;
        }

        private void pbShield_MouseEnter(object sender, EventArgs e) { pbShieldHovered = true; ApplyShieldVisualState(); }
        private void pbShield_MouseLeave(object sender, EventArgs e) { pbShieldHovered = false; pbShieldPressed = false; ApplyShieldVisualState(); }
        private void pbShield_MouseDown(object sender, MouseEventArgs e) { if (!pbShield1.Enabled) return; pbShieldPressed = true; ApplyShieldVisualState(); }
        private void pbShield_MouseUp(object sender, EventArgs e) { if (!pbShield1.Enabled) return; pbShieldPressed = false; ApplyShieldVisualState(); }
        private void pbShield_EnabledChanged(object sender, EventArgs e) { pbShieldHovered = false; pbShieldPressed = false; ApplyShieldVisualState(); }

        private void ApplyShieldVisualState()
        {
            var pb = pbShield1;

            pb.Size = pbShieldOriginalSize;
            pb.Location = pbShieldOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbShieldOriginalBackColor;
            if (pbShieldHovered) pb.BackColor = hudHoverTint;
            if (pbShieldPressed) pb.BackColor = hudPressTint;
        }

        private void pbGamble_MouseEnter(object sender, EventArgs e) { pbGambleHovered = true; ApplyGambleVisualState(); }
        private void pbGamble_MouseLeave(object sender, EventArgs e) { pbGambleHovered = false; pbGamblePressed = false; ApplyGambleVisualState(); }
        private void pbGamble_MouseDown(object sender, MouseEventArgs e) { if (!pbGamble.Enabled) return; pbGamblePressed = true; ApplyGambleVisualState(); }
        private void pbGamble_MouseUp(object sender, EventArgs e) { if (!pbGamble.Enabled) return; pbGamblePressed = false; ApplyGambleVisualState(); }
        private void pbGamble_EnabledChanged(object sender, EventArgs e) { pbGambleHovered = false; pbGamblePressed = false; ApplyGambleVisualState(); }

        private void ApplyGambleVisualState()
        {
            var pb = pbGamble;

            pb.Size = pbGambleOriginalSize;
            pb.Location = pbGambleOriginalLocation;

            if (!pb.Enabled)
            {
                pb.BackColor = Color.FromArgb(15, 25, 40);
                return;
            }

            pb.BackColor = pbGambleOriginalBackColor;
            if (pbGambleHovered) pb.BackColor = hudHoverTint;
            if (pbGamblePressed) pb.BackColor = hudPressTint;
        }

        // ================== BUTTONS ==================
        private void btnRestart_Click(object sender, EventArgs e)
        {
            powerUpUsed = false;
            potionCount = shieldCount = gambleCount = 1;

            potionUsed = shieldUsed = gambleUsed = false;
            potionExpired = shieldExpired = gambleExpired = false;

            shieldQueuedRound = -1;
            immuneNextRound = false;
            gambleActiveThisRound = false;
            roundResolving = false;

            rounds = 1000;
            countRound = 1;
            timerPerRound = 5;
            gameOver = false;

            playerScore = 0;
            computerScore = 0;

            lblRoundTitle.Text = $"ROUND {countRound}";
            btnResult.Text = "RESULT";
            UpdateScoresUI();

            pbRock.Enabled = pbPaper.Enabled = pbScissors.Enabled = true;
            pbPotionPowerup.Enabled = pbShield1.Enabled = pbGamble.Enabled = true;

            pbPotionPowerup.Image = pbPotionOriginalImage;
            pbShield1.Image = pbShieldOriginalImage;
            pbGamble.Image = pbGambleOriginalImage;

            pbPlayerChoice.Image = defaultPlayerMoveImg;
            pbAlienChoice.Image = defaultAlienMoveImg;

            // ✅ new alien on restart
            PickRandomAlienPortrait();

            ApplyRpsVisualState();

            ApplyPotionVisualState();
            ApplyShieldVisualState();
            ApplyGambleVisualState();
            RefreshPotionGambleGate();

            lblTimer.Text = timerPerRound.ToString();

            nextRoundActive = false;
            NextRoundTimer.Stop();
            CountDownTimer.Start();
        }

        private void lblAlienEnemyDetected_Click(object sender, EventArgs e) { }
        private void btnGoBack_Click(object sender, EventArgs e) { Close(); }
        private void btLeaderboards_Click(object sender, EventArgs e) { }
        private void pbAlienChoice_Click(object sender, EventArgs e) { }
    }
}
