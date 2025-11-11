using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ZOPZ_SNIFF.Menus
{
    public partial class UserSentmessage : UserControl
    {
        private const int ImageWidth = 250;  // Default width for GIFs/images
        private const int ImageHeight = 100; // Default height for GIFs/images
        private const int EmojiSize = 32;    // Size for emoji images
        private const int Padding = 10;       // Padding between elements
        private const int MaxTextWidth = 400; // Maximum width for text wrapping

        // Colors from FilterDisplay for consistency
        private static readonly Color _disabledColor = Color.FromArgb(20, 20, 20);
        private static readonly Color _hoverColor = Color.FromArgb(35, 35, 35);

        // Optional: Map emojis to image files
        private static readonly Dictionary<string, string> EmojiMap = new Dictionary<string, string>
        {
            { "😊", @"emojis/happy.png" },
            { "🔥", @"emojis/fire.png" }
            // Add more mappings as needed
        };

        private Label UsernameLbl;
        private Label MessageLbl;

        public UserSentmessage(string? poster, string? message)
        {
            // Initialize control
            this.DoubleBuffered = true; // Reduce flicker
            this.BackColor = _disabledColor;
            this.Cursor = Cursors.Hand;
            this.MouseEnter += (s, e) => { this.BackColor = _hoverColor; };
            this.MouseLeave += (s, e) => { this.BackColor = _disabledColor; };

            // Initialize Username label
            UsernameLbl = new Label
            {
                Text = poster ?? "Unknown",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(Padding, Padding)
            };

            // Initialize Message label
            MessageLbl = new Label
            {
                Font = new Font("Segoe UI Emoji", 10),
                ForeColor = Color.LightGray,
                AutoSize = true,
                MaximumSize = new Size(MaxTextWidth, 0),
                Location = new Point(Padding, UsernameLbl.Bottom + Padding)
            };

            this.Controls.Add(UsernameLbl);
            this.Controls.Add(MessageLbl);

            DisplayMessage(message);
            AutoSizeControl();
            ApplyRoundedCorners();
        }

        private void DisplayMessage(string? message)
        {
            if (string.IsNullOrEmpty(message))
            {
                MessageLbl.Text = "";
                AutoSizeControl();
                return;
            }

            // Remove previous PictureBoxes
            for (int i = Controls.Count - 1; i >= 0; i--)
            {
                if (Controls[i] is PictureBox)
                    Controls.RemoveAt(i);
            }

            // Split message into parts
            string[] parts = message.Split(' ');
            string textAccumulator = "";
            int currentYOffset = UsernameLbl.Bottom + Padding;
            int maxWidth = MaxTextWidth;

            foreach (var part in parts)
            {
                bool isImage = Uri.IsWellFormedUriString(part, UriKind.Absolute) &&
                               (part.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                                part.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                part.EndsWith(".gif", StringComparison.OrdinalIgnoreCase));
                bool isEmoji = EmojiMap.ContainsKey(part) || IsUnicodeEmoji(part);

                if (isImage || isEmoji)
                {
                    // Create a label for accumulated text
                    if (!string.IsNullOrEmpty(textAccumulator))
                    {
                        var textLabel = new Label
                        {
                            Text = textAccumulator.Trim(),
                            Font = new Font("Segoe UI Emoji", 10),
                            ForeColor = Color.LightGray,
                            AutoSize = true,
                            MaximumSize = new Size(MaxTextWidth, 0),
                            Location = new Point(Padding, currentYOffset)
                        };
                        this.Controls.Add(textLabel);
                        currentYOffset += textLabel.Height + Padding;
                        maxWidth = Math.Max(maxWidth, TextRenderer.MeasureText(textLabel.Text, textLabel.Font).Width);
                        textAccumulator = "";
                    }

                    if (isImage)
                    {
                        // Handle image URLs
                        PictureBox pic = new PictureBox
                        {
                            SizeMode = PictureBoxSizeMode.Zoom,
                            BackColor = Color.Transparent,
                            Size = new Size(ImageWidth, ImageHeight),
                            Location = new Point(Padding, currentYOffset)
                        };

                        try
                        {
                            pic.LoadAsync(part);
                            this.Controls.Add(pic);
                            currentYOffset += pic.Height + Padding;
                            maxWidth = Math.Max(maxWidth, pic.Width);
                        }
                        catch
                        {
                            textAccumulator += part + " ";
                        }
                    }
                    else if (isEmoji)
                    {
                        // Handle emojis
                        string imagePath = EmojiMap.ContainsKey(part) ? EmojiMap[part] : null;
                        if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                        {
                            PictureBox pic = new PictureBox
                            {
                                SizeMode = PictureBoxSizeMode.Zoom,
                                BackColor = Color.Transparent,
                                Size = new Size(EmojiSize, EmojiSize),
                                Location = new Point(Padding, currentYOffset)
                            };
                            try
                            {
                                pic.Image = Image.FromFile(imagePath);
                                this.Controls.Add(pic);
                                currentYOffset += pic.Height + Padding;
                                maxWidth = Math.Max(maxWidth, pic.Width);
                            }
                            catch
                            {
                                textAccumulator += part + " ";
                            }
                        }
                        else
                        {
                            textAccumulator += part + " ";
                        }
                    }
                }
                else
                {
                    if (textAccumulator.Length > 0) textAccumulator += " ";
                    textAccumulator += part;
                }
            }

            // Add remaining text
            if (!string.IsNullOrEmpty(textAccumulator))
            {
                MessageLbl.Text = textAccumulator.Trim();
                MessageLbl.Location = new Point(Padding, currentYOffset);
                currentYOffset += MessageLbl.Height + Padding;
                maxWidth = Math.Max(maxWidth, TextRenderer.MeasureText(MessageLbl.Text, MessageLbl.Font).Width);
            }

            AutoSizeControl(maxWidth, currentYOffset);
        }

        private bool IsUnicodeEmoji(string text)
        {
            return text.Length == 1 && char.IsSurrogatePair(text, 0) || text.Length == 2 && char.IsSurrogatePair(text, 0);
        }

        private void AutoSizeControl(int maxWidth = MaxTextWidth, int totalHeight = 0)
        {
            if (totalHeight == 0)
            {
                int bottom = 0;
                int right = 0;

                foreach (Control c in Controls)
                {
                    bottom = Math.Max(bottom, c.Bottom);
                    right = Math.Max(right, c.Right);
                }

                totalHeight = bottom + Padding;
                maxWidth = right + Padding;
            }

            this.Size = new Size(maxWidth + Padding, totalHeight + Padding);
        }

        private void ApplyRoundedCorners()
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int radius = 12;
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                this.Region = new Region(path);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyRoundedCorners();
        }
    }
}