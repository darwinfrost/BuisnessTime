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
            this.storeCodeTxt = new System.Windows.Forms.TextBox();
            this.storeCodeLbl = new System.Windows.Forms.Label();
            this.clientNameTxt = new System.Windows.Forms.TextBox();
            this.clientLbl = new System.Windows.Forms.Label();
            this.ocrTxt = new System.Windows.Forms.TextBox();
            this.ocrLbl = new System.Windows.Forms.Label();
            this.partNumberTxt = new System.Windows.Forms.TextBox();
            this.addBtn = new System.Windows.Forms.Button();
            this.descTxt = new System.Windows.Forms.TextBox();
            this.quantityTxt = new System.Windows.Forms.TextBox();
            this.priceTxt = new System.Windows.Forms.TextBox();
            this.partNumLbl = new System.Windows.Forms.Label();
            this.descLbl = new System.Windows.Forms.Label();
            this.quantityLbl = new System.Windows.Forms.Label();
            this.priceLbl = new System.Windows.Forms.Label();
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
            this.createBtn.Location = new System.Drawing.Point(231, 394);
            this.createBtn.Name = "createBtn";
            this.createBtn.Size = new System.Drawing.Size(172, 45);
            this.createBtn.TabIndex = 2;
            this.createBtn.Text = "Create";
            this.createBtn.UseVisualStyleBackColor = true;
            this.createBtn.Click += new System.EventHandler(this.createBtn_Click);
            // 
            // storeCodeTxt
            // 
            this.storeCodeTxt.Location = new System.Drawing.Point(107, 87);
            this.storeCodeTxt.Name = "storeCodeTxt";
            this.storeCodeTxt.Size = new System.Drawing.Size(100, 22);
            this.storeCodeTxt.TabIndex = 3;
            this.storeCodeTxt.TextChanged += new System.EventHandler(this.storeCodeTxt_TextChanged);
            // 
            // storeCodeLbl
            // 
            this.storeCodeLbl.AutoSize = true;
            this.storeCodeLbl.Location = new System.Drawing.Point(107, 65);
            this.storeCodeLbl.Name = "storeCodeLbl";
            this.storeCodeLbl.Size = new System.Drawing.Size(78, 16);
            this.storeCodeLbl.TabIndex = 4;
            this.storeCodeLbl.Text = "Store Code:";
            // 
            // clientNameTxt
            // 
            this.clientNameTxt.Location = new System.Drawing.Point(107, 159);
            this.clientNameTxt.Name = "clientNameTxt";
            this.clientNameTxt.Size = new System.Drawing.Size(100, 22);
            this.clientNameTxt.TabIndex = 5;
            this.clientNameTxt.TextChanged += new System.EventHandler(this.clientNameTxt_TextChanged);
            // 
            // clientLbl
            // 
            this.clientLbl.AutoSize = true;
            this.clientLbl.Location = new System.Drawing.Point(110, 140);
            this.clientLbl.Name = "clientLbl";
            this.clientLbl.Size = new System.Drawing.Size(83, 16);
            this.clientLbl.TabIndex = 6;
            this.clientLbl.Text = "Client Name:";
            // 
            // ocrTxt
            // 
            this.ocrTxt.Location = new System.Drawing.Point(107, 218);
            this.ocrTxt.Name = "ocrTxt";
            this.ocrTxt.Size = new System.Drawing.Size(100, 22);
            this.ocrTxt.TabIndex = 7;
            this.ocrTxt.TextChanged += new System.EventHandler(this.ocrTxt_TextChanged);
            // 
            // ocrLbl
            // 
            this.ocrLbl.AutoSize = true;
            this.ocrLbl.Location = new System.Drawing.Point(113, 196);
            this.ocrLbl.Name = "ocrLbl";
            this.ocrLbl.Size = new System.Drawing.Size(39, 16);
            this.ocrLbl.TabIndex = 8;
            this.ocrLbl.Text = "OCR:";
            // 
            // partNumberTxt
            // 
            this.partNumberTxt.Location = new System.Drawing.Point(361, 106);
            this.partNumberTxt.Name = "partNumberTxt";
            this.partNumberTxt.Size = new System.Drawing.Size(100, 22);
            this.partNumberTxt.TabIndex = 9;
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(495, 146);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(75, 23);
            this.addBtn.TabIndex = 10;
            this.addBtn.Text = "Add Part";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // descTxt
            // 
            this.descTxt.Location = new System.Drawing.Point(361, 134);
            this.descTxt.Name = "descTxt";
            this.descTxt.Size = new System.Drawing.Size(100, 22);
            this.descTxt.TabIndex = 11;
            // 
            // quantityTxt
            // 
            this.quantityTxt.Location = new System.Drawing.Point(361, 162);
            this.quantityTxt.Name = "quantityTxt";
            this.quantityTxt.Size = new System.Drawing.Size(100, 22);
            this.quantityTxt.TabIndex = 12;
            // 
            // priceTxt
            // 
            this.priceTxt.Location = new System.Drawing.Point(361, 190);
            this.priceTxt.Name = "priceTxt";
            this.priceTxt.Size = new System.Drawing.Size(100, 22);
            this.priceTxt.TabIndex = 13;
            // 
            // partNumLbl
            // 
            this.partNumLbl.AutoSize = true;
            this.partNumLbl.Location = new System.Drawing.Point(270, 112);
            this.partNumLbl.Name = "partNumLbl";
            this.partNumLbl.Size = new System.Drawing.Size(85, 16);
            this.partNumLbl.TabIndex = 14;
            this.partNumLbl.Text = "Part Number:";
            // 
            // descLbl
            // 
            this.descLbl.AutoSize = true;
            this.descLbl.Location = new System.Drawing.Point(277, 137);
            this.descLbl.Name = "descLbl";
            this.descLbl.Size = new System.Drawing.Size(78, 16);
            this.descLbl.TabIndex = 15;
            this.descLbl.Text = "Description:";
            // 
            // quantityLbl
            // 
            this.quantityLbl.AutoSize = true;
            this.quantityLbl.Location = new System.Drawing.Point(297, 165);
            this.quantityLbl.Name = "quantityLbl";
            this.quantityLbl.Size = new System.Drawing.Size(58, 16);
            this.quantityLbl.TabIndex = 16;
            this.quantityLbl.Text = "Quantity:";
            // 
            // priceLbl
            // 
            this.priceLbl.AutoSize = true;
            this.priceLbl.Location = new System.Drawing.Point(308, 195);
            this.priceLbl.Name = "priceLbl";
            this.priceLbl.Size = new System.Drawing.Size(41, 16);
            this.priceLbl.TabIndex = 17;
            this.priceLbl.Text = "Price:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1213, 627);
            this.Controls.Add(this.priceLbl);
            this.Controls.Add(this.quantityLbl);
            this.Controls.Add(this.descLbl);
            this.Controls.Add(this.partNumLbl);
            this.Controls.Add(this.priceTxt);
            this.Controls.Add(this.quantityTxt);
            this.Controls.Add(this.descTxt);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.partNumberTxt);
            this.Controls.Add(this.ocrLbl);
            this.Controls.Add(this.ocrTxt);
            this.Controls.Add(this.clientLbl);
            this.Controls.Add(this.clientNameTxt);
            this.Controls.Add(this.storeCodeLbl);
            this.Controls.Add(this.storeCodeTxt);
            this.Controls.Add(this.createBtn);
            this.Controls.Add(this.exampleLbl);
            this.Controls.Add(this.exampleTxt);
            this.Name = "Form1";
            this.Text = "Invoices";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox exampleTxt;
        private System.Windows.Forms.Label exampleLbl;
        private System.Windows.Forms.Button createBtn;
        private System.Windows.Forms.TextBox storeCodeTxt;
        private System.Windows.Forms.Label storeCodeLbl;
        private System.Windows.Forms.TextBox clientNameTxt;
        private System.Windows.Forms.Label clientLbl;
        private System.Windows.Forms.TextBox ocrTxt;
        private System.Windows.Forms.Label ocrLbl;
        private System.Windows.Forms.TextBox partNumberTxt;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.TextBox descTxt;
        private System.Windows.Forms.TextBox quantityTxt;
        private System.Windows.Forms.TextBox priceTxt;
        private System.Windows.Forms.Label partNumLbl;
        private System.Windows.Forms.Label descLbl;
        private System.Windows.Forms.Label quantityLbl;
        private System.Windows.Forms.Label priceLbl;
    }
}

