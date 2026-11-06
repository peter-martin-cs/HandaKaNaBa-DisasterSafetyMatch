using DisasterSafetyMatch.Models;
using DisasterSafetyMatch.Services;

namespace DisasterSafetyMatch;

public sealed class MainForm : Form
{
    private readonly GameManager game = new();
    private readonly Label heartsLabel = new();
    private readonly Label scoreLabel = new();
    private readonly Label comboLabel = new();
    private readonly Label pairsLabel = new();
    private readonly Label messageLabel = new();
    private readonly TableLayoutPanel boardPanel = new();
    private readonly Dictionary<Button, Card> cardButtons = new();
    private readonly System.Windows.Forms.Timer hideTimer = new();
    private Button? firstButton;
    private Button? secondButton;

    public MainForm()
    {
        Text = "Handa Ka Na Ba? - Disaster Safety Match";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 700);
        BackColor = Color.FromArgb(245, 248, 250);
        Font = new Font("Segoe UI", 10F);

        BuildInterface();
        hideTimer.Interval = 900;
        hideTimer.Tick += HideTimer_Tick;
        StartGame();
    }

    private void BuildInterface()
    {
        var title = new Label
        {
            Text = "HANDA KA NA BA?",
            Dock = DockStyle.Top,
            Height = 58,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 67, 96)
        };

        var subtitle = new Label
        {
            Text = "DISASTER SAFETY MATCH  |  Match every hazard with the correct safety action",
            Dock = DockStyle.Top,
            Height = 34,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(70, 90, 100)
        };

        var stats = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(18, 8, 18, 4)
        };
        ConfigureStatLabel(heartsLabel, Color.Firebrick);
        ConfigureStatLabel(scoreLabel, Color.DarkGreen);
        ConfigureStatLabel(comboLabel, Color.DarkOrange);
        ConfigureStatLabel(pairsLabel, Color.DarkSlateBlue);
        stats.Controls.AddRange(new Control[] { heartsLabel, scoreLabel, comboLabel, pairsLabel });

        messageLabel.Dock = DockStyle.Top;
        messageLabel.Height = 45;
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        messageLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        messageLabel.ForeColor = Color.FromArgb(21, 67, 96);

        boardPanel.Dock = DockStyle.Fill;
        boardPanel.Padding = new Padding(25, 8, 25, 8);
        boardPanel.ColumnCount = 4;
        boardPanel.RowCount = 4;
        boardPanel.BackColor = Color.FromArgb(225, 235, 238);
        for (int i = 0; i < 4; i++)
        {
            boardPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            boardPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        }

        var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 62 };
        var newGameButton = new Button
        {
            Text = "NEW GAME",
            Width = 140,
            Height = 38,
            Location = new Point(25, 10),
            BackColor = Color.FromArgb(21, 67, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        newGameButton.Click += (_, _) => StartGame();
        bottomBar.Controls.Add(newGameButton);

        Controls.Add(boardPanel);
        Controls.Add(bottomBar);
        Controls.Add(messageLabel);
        Controls.Add(stats);
        Controls.Add(subtitle);
        Controls.Add(title);
    }

    private static void ConfigureStatLabel(Label label, Color color)
    {
        label.AutoSize = true;
        label.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        label.ForeColor = color;
        label.Margin = new Padding(18, 5, 18, 5);
    }

    private void StartGame()
    {
        hideTimer.Stop();
        game.StartNewGame();
        firstButton = null;
        secondButton = null;
        boardPanel.Controls.Clear();
        cardButtons.Clear();

        foreach (Card card in game.Board.Cards)
        {
            var button = new Button
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(7),
                Text = "?",
                Tag = card,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                BackColor = Color.FromArgb(42, 119, 142),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.Click += CardButton_Click;
            cardButtons.Add(button, card);
            boardPanel.Controls.Add(button);
        }

        messageLabel.Text = "Choose two cards. Match a disaster with its safety action.";
        UpdateStats();
    }

    private void CardButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.Tag is not Card card ||
            hideTimer.Enabled || card.IsMatched)
        {
            return;
        }

        Reveal(button, card);
        MatchResult result = game.SelectCard(card);

        if (game.FirstCard == card && game.SecondCard is null)
        {
            firstButton = button;
            messageLabel.Text = "Now choose the safety action that belongs with it.";
            return;
        }

        secondButton = button;
        UpdateStats();

        if (result == MatchResult.Correct)
        {
            button.BackColor = Color.FromArgb(62, 142, 65);
            firstButton!.BackColor = Color.FromArgb(62, 142, 65);
            messageLabel.Text = "Correct! Preparedness saves lives.";
            game.ClearSelection();
            firstButton = null;
            secondButton = null;
            if (game.HasWon)
            {
                messageLabel.Text = $"YOU WIN! Final score: {game.Player.Score}.";
            }
        }
        else
        {
            button.BackColor = Color.FromArgb(190, 65, 65);
            firstButton!.BackColor = Color.FromArgb(190, 65, 65);
            messageLabel.Text = game.HasLost
                ? "GAME OVER. Review the safety actions and try again."
                : "Not a match. You lost one heart and your combo reset.";
            hideTimer.Start();
        }
    }

    private void Reveal(Button button, Card card)
    {
        button.Text = $"{card.GetCardType()}\n\n{card.Title}\n{card.Description}";
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        button.ForeColor = Color.FromArgb(20, 45, 55);
        button.BackColor = card is DisasterCard
            ? Color.FromArgb(255, 224, 178)
            : Color.FromArgb(190, 226, 238);
    }

    private void HideTimer_Tick(object? sender, EventArgs e)
    {
        hideTimer.Stop();
        if (firstButton is not null && secondButton is not null)
        {
            firstButton.Text = "?";
            secondButton.Text = "?";
            firstButton.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            secondButton.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            firstButton.ForeColor = Color.White;
            secondButton.ForeColor = Color.White;
            firstButton.BackColor = Color.FromArgb(42, 119, 142);
            secondButton.BackColor = Color.FromArgb(42, 119, 142);
        }
        game.ClearSelection();
        firstButton = null;
        secondButton = null;
        UpdateStats();
    }

    private void UpdateStats()
    {
        heartsLabel.Text = $"HEARTS: {new string('♥', game.Player.Hearts)}";
        scoreLabel.Text = $"SCORE: {game.Player.Score}";
        comboLabel.Text = $"COMBO: {game.Player.Combo} (BEST {game.Player.BestCombo})";
        pairsLabel.Text = $"PAIRS: {game.Board.MatchedPairs}/{game.Board.TotalPairs}";
    }
}
