namespace Lab8_OPAM_Hatrak
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            buttonMove = new Button();
           
            buttonOK = new Button();
            SuspendLayout();
            // 
            // buttonMove
            // 
            buttonMove.Location = new Point(195, 123);
            buttonMove.Name = "buttonMove";
            buttonMove.Size = new Size(94, 29);
            buttonMove.TabIndex = 0;
            buttonMove.Text = "buttonMove";
            buttonMove.UseVisualStyleBackColor = true;
            buttonMove.Click += buttonMove_Click;
            // 
            // timer1
            // 
           
            // 
            // buttonOK
            // 
            buttonOK.Location = new Point(195, 60);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(94, 29);
            buttonOK.TabIndex = 1;
            buttonOK.Text = "Ok";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += this.buttonOK_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 450);
            Controls.Add(buttonOK);
            Controls.Add(buttonMove);
            Name = "MainForm";
            Text = "buttonMove";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonMove;
        
        private Button buttonOK;
    }
}
