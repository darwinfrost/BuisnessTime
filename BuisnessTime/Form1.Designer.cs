namespace BuisnessTime
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.exampleTxt = new System.Windows.Forms.TextBox();
            this.exampleLbl = new System.Windows.Forms.Label();
            this.createBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // exampleTxt
            // 
            this.exampleTxt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.exampleTxt.Location = new System.Drawing.Point(679, 140);
            this.exampleTxt.Multiline = true;
            this.exampleTxt.Name = "exampleTxt";
            this.exampleTxt.ReadOnly = true;
            this.exampleTxt.Size = new System.Drawing.Size(401, 266);
            this.exampleTxt.TabIndex = 0;
            this.exampleTxt.Text = resources.GetString("exampleTxt.Text");
            // 
            // exampleLbl
            // 
            this.exampleLbl.AutoSize = true;
            this.exampleLbl.Location = new System.Drawing.Point(676, 87);
            this.exampleLbl.Name = "exampleLbl";
            this.exampleLbl.Size = new System.Drawing.Size(58, 16);
            this.exampleLbl.TabIndex = 1;
            this.exampleLbl.Text = "Preview:";
            // 
            // createBtn
            // 
            this.createBtn.Location = new System.Drawing.Point(463, 540);
            this.createBtn.Name = "createBtn";
            this.createBtn.Size = new System.Drawing.Size(75, 23);
            this.createBtn.TabIndex = 2;
            this.createBtn.Text = "Create";
            this.createBtn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 627);
            this.Controls.Add(this.createBtn);
            this.Controls.Add(this.exampleLbl);
            this.Controls.Add(this.exampleTxt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox exampleTxt;
        private System.Windows.Forms.Label exampleLbl;
        private System.Windows.Forms.Button createBtn;
    }
}

