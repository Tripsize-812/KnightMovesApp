namespace KnightMovesApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelBoard;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonAutoMove;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Label labelTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBoard = new System.Windows.Forms.Panel();
            this.buttonReset = new System.Windows.Forms.Button();
            this.buttonAutoMove = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panelBoard
            // 
            this.panelBoard.Location = new System.Drawing.Point(12, 80);
            this.panelBoard.Name = "panelBoard";
            this.panelBoard.Size = new System.Drawing.Size(480, 480);
            this.panelBoard.TabIndex = 0;
            // 
            // buttonReset
            // 
            this.buttonReset.Enabled = false;
            this.buttonReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.buttonReset.Location = new System.Drawing.Point(12, 570);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(230, 40);
            this.buttonReset.TabIndex = 1;
            this.buttonReset.Text = "Сброс / Новая игра";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.ButtonReset_Click);
            // 
            // buttonAutoMove
            // 
            this.buttonAutoMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.buttonAutoMove.Location = new System.Drawing.Point(262, 570);
            this.buttonAutoMove.Name = "buttonAutoMove";
            this.buttonAutoMove.Size = new System.Drawing.Size(230, 40);
            this.buttonAutoMove.TabIndex = 2;
            this.buttonAutoMove.Text = "Автоматический ход";
            this.buttonAutoMove.UseVisualStyleBackColor = true;
            this.buttonAutoMove.Click += new System.EventHandler(this.ButtonAutoMove_Click);
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelInfo.Location = new System.Drawing.Point(12, 620);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(514, 40);
            this.labelInfo.TabIndex = 3;
            this.labelInfo.Text = "Инструкция:\r\n• Кликните на любую клетку, чтобы начать ход коня оттуда";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(12, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(401, 58);
            this.labelTitle.TabIndex = 4;
            this.labelTitle.Text = "Обход шахматной доски конём\r\nСлучайные ходы";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(504, 680);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.buttonAutoMove);
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.panelBoard);
            this.Name = "Form1";
            this.Text = "Практическая работа №8 Перов Владислав";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}