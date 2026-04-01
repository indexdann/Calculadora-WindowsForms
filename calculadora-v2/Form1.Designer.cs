namespace calculadora_v2
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            txtHistorico = new TextBox();
            txtVisor = new TextBox();
            label1 = new Label();
            btnCE = new Button();
            btnC = new Button();
            btnApagar = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn0 = new Button();
            btnVirgula = new Button();
            btnMais = new Button();
            btnMenos = new Button();
            button14 = new Button();
            btnIgual = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDivisao = new Button();
            SuspendLayout();
            // 
            // txtHistorico
            // 
            txtHistorico.Enabled = false;
            txtHistorico.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHistorico.Location = new Point(12, 74);
            txtHistorico.Name = "txtHistorico";
            txtHistorico.Size = new Size(366, 31);
            txtHistorico.TabIndex = 0;
            txtHistorico.TextAlign = HorizontalAlignment.Right;
            // 
            // txtVisor
            // 
            txtVisor.Enabled = false;
            txtVisor.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtVisor.Location = new Point(12, 107);
            txtVisor.Name = "txtVisor";
            txtVisor.Size = new Size(366, 61);
            txtVisor.TabIndex = 0;
            txtVisor.Text = "0";
            txtVisor.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(135, 41);
            label1.TabIndex = 1;
            label1.Text = "☰ Menu";
            label1.Click += label1_Click;
            // 
            // btnCE
            // 
            btnCE.Font = new Font("Segoe UI", 13.8F);
            btnCE.Location = new Point(12, 184);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(87, 61);
            btnCE.TabIndex = 2;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += btnCE_Click;
            // 
            // btnC
            // 
            btnC.Font = new Font("Segoe UI", 13.8F);
            btnC.Location = new Point(105, 184);
            btnC.Name = "btnC";
            btnC.Size = new Size(87, 61);
            btnC.TabIndex = 2;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btnApagar
            // 
            btnApagar.Font = new Font("Segoe UI", 13.8F);
            btnApagar.Location = new Point(198, 184);
            btnApagar.Name = "btnApagar";
            btnApagar.Size = new Size(87, 61);
            btnApagar.TabIndex = 2;
            btnApagar.Text = "⌫";
            btnApagar.UseVisualStyleBackColor = true;
            btnApagar.Click += btnApagar_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 13.8F);
            btn1.Location = new Point(12, 251);
            btn1.Name = "btn1";
            btn1.Size = new Size(87, 61);
            btn1.TabIndex = 2;
            btn1.Text = "1\r\n";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += ClicouBotao_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 13.8F);
            btn2.Location = new Point(105, 251);
            btn2.Name = "btn2";
            btn2.Size = new Size(87, 61);
            btn2.TabIndex = 2;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += ClicouBotao_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 13.8F);
            btn3.Location = new Point(198, 251);
            btn3.Name = "btn3";
            btn3.Size = new Size(87, 61);
            btn3.TabIndex = 2;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += ClicouBotao_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 13.8F);
            btn4.Location = new Point(12, 318);
            btn4.Name = "btn4";
            btn4.Size = new Size(87, 61);
            btn4.TabIndex = 2;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += ClicouBotao_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 13.8F);
            btn5.Location = new Point(105, 318);
            btn5.Name = "btn5";
            btn5.Size = new Size(87, 61);
            btn5.TabIndex = 2;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += ClicouBotao_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 13.8F);
            btn6.Location = new Point(198, 318);
            btn6.Name = "btn6";
            btn6.Size = new Size(87, 61);
            btn6.TabIndex = 2;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += ClicouBotao_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 13.8F);
            btn0.Location = new Point(12, 452);
            btn0.Name = "btn0";
            btn0.Size = new Size(180, 61);
            btn0.TabIndex = 2;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += ClicouBotao_Click;
            // 
            // btnVirgula
            // 
            btnVirgula.Font = new Font("Segoe UI", 13.8F);
            btnVirgula.Location = new Point(198, 452);
            btnVirgula.Name = "btnVirgula";
            btnVirgula.Size = new Size(87, 61);
            btnVirgula.TabIndex = 2;
            btnVirgula.Text = ",";
            btnVirgula.UseVisualStyleBackColor = true;
            btnVirgula.Click += ClicouBotao_Click;
            // 
            // btnMais
            // 
            btnMais.Font = new Font("Segoe UI", 13.8F);
            btnMais.Location = new Point(291, 184);
            btnMais.Name = "btnMais";
            btnMais.Size = new Size(87, 61);
            btnMais.TabIndex = 2;
            btnMais.Text = "+";
            btnMais.UseVisualStyleBackColor = true;
            btnMais.Click += btnMais_Click;
            // 
            // btnMenos
            // 
            btnMenos.Font = new Font("Segoe UI", 13.8F);
            btnMenos.Location = new Point(291, 251);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(87, 61);
            btnMenos.TabIndex = 2;
            btnMenos.Text = "−";
            btnMenos.UseVisualStyleBackColor = true;
            btnMenos.Click += btnMenos_Click;
            // 
            // button14
            // 
            button14.Font = new Font("Segoe UI", 13.8F);
            button14.Location = new Point(291, 318);
            button14.Name = "button14";
            button14.Size = new Size(87, 61);
            button14.TabIndex = 2;
            button14.Text = "×";
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // btnIgual
            // 
            btnIgual.Font = new Font("Segoe UI", 13.8F);
            btnIgual.Location = new Point(291, 452);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(87, 61);
            btnIgual.TabIndex = 2;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 13.8F);
            btn7.Location = new Point(12, 385);
            btn7.Name = "btn7";
            btn7.Size = new Size(87, 61);
            btn7.TabIndex = 2;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += ClicouBotao_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 13.8F);
            btn8.Location = new Point(105, 385);
            btn8.Name = "btn8";
            btn8.Size = new Size(87, 61);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += ClicouBotao_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 13.8F);
            btn9.Location = new Point(198, 385);
            btn9.Name = "btn9";
            btn9.Size = new Size(87, 61);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += ClicouBotao_Click;
            // 
            // btnDivisao
            // 
            btnDivisao.Font = new Font("Segoe UI", 13.8F);
            btnDivisao.Location = new Point(291, 385);
            btnDivisao.Name = "btnDivisao";
            btnDivisao.Size = new Size(87, 61);
            btnDivisao.TabIndex = 2;
            btnDivisao.Text = "÷";
            btnDivisao.UseVisualStyleBackColor = true;
            btnDivisao.Click += btnDivisao_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 526);
            Controls.Add(btnIgual);
            Controls.Add(btnVirgula);
            Controls.Add(btnDivisao);
            Controls.Add(button14);
            Controls.Add(btnMenos);
            Controls.Add(btn9);
            Controls.Add(btn6);
            Controls.Add(btnMais);
            Controls.Add(btn3);
            Controls.Add(btn8);
            Controls.Add(btnApagar);
            Controls.Add(btn5);
            Controls.Add(btn7);
            Controls.Add(btn0);
            Controls.Add(btn4);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnC);
            Controls.Add(btnCE);
            Controls.Add(label1);
            Controls.Add(txtVisor);
            Controls.Add(txtHistorico);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHistorico;
        private TextBox txtVisor;
        private Label label1;
        private Button btnCE;
        private Button btnC;
        private Button btnApagar;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn0;
        private Button btnVirgula;
        private Button btnMais;
        private Button btnMenos;
        private Button button14;
        private Button btnIgual;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnDivisao;
    }
}
