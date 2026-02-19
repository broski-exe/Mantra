namespace Mantra
{
    partial class Mantra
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mantra));
            txtMantra = new TextBox();
            txtInput = new TextBox();
            txtButton = new Button();
            SuspendLayout();
            // 
            // txtMantra
            // 
            txtMantra.BackColor = SystemColors.ControlDarkDark;
            txtMantra.ForeColor = SystemColors.GradientActiveCaption;
            txtMantra.Location = new Point(485, 222);
            txtMantra.Name = "txtMantra";
            txtMantra.Size = new Size(158, 27);
            txtMantra.TabIndex = 0;
            txtMantra.Text = "Enter Today's Mantra:";
            txtMantra.TextAlign = HorizontalAlignment.Center;
            txtMantra.TextChanged += txtMantra_TextChanged;
            // 
            // txtInput
            // 
            txtInput.BackColor = SystemColors.Control;
            txtInput.ForeColor = SystemColors.Desktop;
            txtInput.Location = new Point(423, 276);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(292, 27);
            txtInput.TabIndex = 1;
            txtInput.TextAlign = HorizontalAlignment.Center;
            txtInput.TextChanged += textBox1_TextChanged;
            // 
            // txtButton
            // 
            txtButton.Location = new Point(436, 344);
            txtButton.Name = "txtButton";
            txtButton.Size = new Size(262, 56);
            txtButton.TabIndex = 2;
            txtButton.Text = "submit";
            txtButton.UseVisualStyleBackColor = true;
            txtButton.Click += txtButton_Click;
            // 
            // Mantra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1102, 666);
            Controls.Add(txtButton);
            Controls.Add(txtInput);
            Controls.Add(txtMantra);
            Name = "Mantra";
            Load += Mantra_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMantra;
        private TextBox txtInput;
        private Button txtButton;
    }
}
