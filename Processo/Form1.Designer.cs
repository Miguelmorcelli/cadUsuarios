namespace Processo
{
    partial class Form1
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
            LBL_RM = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            TXT_RM = new TextBox();
            LBL_CPF = new Label();
            TXT_NAME = new TextBox();
            LBL_NAME = new Label();
            LBL_DATA_DE_NASCIMENTO = new Label();
            dateTimePicker1 = new DateTimePicker();
            LBL_SEXO = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            LBL_NATURALIDADE = new Label();
            BTN_EXIBIR = new Button();
            BTN_LIMPAR = new Button();
            BTN_FECHAR = new Button();
            BTN_INFORMACOES_DO_SISTEMA = new Button();
            BTN_BLOCO_DE_NOTAS = new Button();
            BTN_CALCULADORA = new Button();
            BTN_GERENCIADOR_DE_TAREFAS = new Button();
            BTN_PAINEL_DE_CONTROLE = new Button();
            BTN_GOOGLE_CRHOME = new Button();
            listBox1 = new ListBox();
            masked_TXT_BOX_CPF = new MaskedTextBox();
            SuspendLayout();
            // 
            // LBL_RM
            // 
            LBL_RM.AutoSize = true;
            LBL_RM.Location = new Point(58, 9);
            LBL_RM.Name = "LBL_RM";
            LBL_RM.Size = new Size(25, 15);
            LBL_RM.TabIndex = 9;
            LBL_RM.Text = "RM";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // TXT_RM
            // 
            TXT_RM.Font = new Font("Microsoft Sans Serif", 15F);
            TXT_RM.Location = new Point(59, 27);
            TXT_RM.Name = "TXT_RM";
            TXT_RM.Size = new Size(112, 30);
            TXT_RM.TabIndex = 11;
            // 
            // LBL_CPF
            // 
            LBL_CPF.AutoSize = true;
            LBL_CPF.Location = new Point(207, 9);
            LBL_CPF.Name = "LBL_CPF";
            LBL_CPF.Size = new Size(28, 15);
            LBL_CPF.TabIndex = 14;
            LBL_CPF.Text = "CPF";
            // 
            // TXT_NAME
            // 
            TXT_NAME.Font = new Font("Segoe UI", 15F);
            TXT_NAME.Location = new Point(421, 27);
            TXT_NAME.Name = "TXT_NAME";
            TXT_NAME.Size = new Size(420, 34);
            TXT_NAME.TabIndex = 16;
            // 
            // LBL_NAME
            // 
            LBL_NAME.AutoSize = true;
            LBL_NAME.Location = new Point(421, 9);
            LBL_NAME.Name = "LBL_NAME";
            LBL_NAME.Size = new Size(42, 15);
            LBL_NAME.TabIndex = 15;
            LBL_NAME.Text = "NOME";
            // 
            // LBL_DATA_DE_NASCIMENTO
            // 
            LBL_DATA_DE_NASCIMENTO.AutoSize = true;
            LBL_DATA_DE_NASCIMENTO.Location = new Point(59, 109);
            LBL_DATA_DE_NASCIMENTO.Name = "LBL_DATA_DE_NASCIMENTO";
            LBL_DATA_DE_NASCIMENTO.Size = new Size(112, 15);
            LBL_DATA_DE_NASCIMENTO.TabIndex = 17;
            LBL_DATA_DE_NASCIMENTO.Text = "Data de nascimento";
            LBL_DATA_DE_NASCIMENTO.Click += label4_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(59, 135);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(265, 23);
            dateTimePicker1.TabIndex = 20;
            // 
            // LBL_SEXO
            // 
            LBL_SEXO.AutoSize = true;
            LBL_SEXO.Location = new Point(356, 109);
            LBL_SEXO.Name = "LBL_SEXO";
            LBL_SEXO.Size = new Size(35, 15);
            LBL_SEXO.TabIndex = 21;
            LBL_SEXO.Text = "SEXO";
            LBL_SEXO.Click += label5_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Masculino", "Feminino" });
            comboBox1.Location = new Point(356, 135);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(117, 23);
            comboBox1.TabIndex = 23;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Taquaritinga ", "Monte Alto", "Nova América", "Guariroba", "Jurupema", "Itapolis", "Jaboticabal ", "Guariba", "Fernando Prestes", "Matão" });
            comboBox2.Location = new Point(496, 135);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(345, 23);
            comboBox2.TabIndex = 25;
            // 
            // LBL_NATURALIDADE
            // 
            LBL_NATURALIDADE.AutoSize = true;
            LBL_NATURALIDADE.Location = new Point(496, 109);
            LBL_NATURALIDADE.Name = "LBL_NATURALIDADE";
            LBL_NATURALIDADE.Size = new Size(75, 15);
            LBL_NATURALIDADE.TabIndex = 24;
            LBL_NATURALIDADE.Text = "Naturalidade";
            // 
            // BTN_EXIBIR
            // 
            BTN_EXIBIR.BackColor = SystemColors.HighlightText;
            BTN_EXIBIR.Location = new Point(59, 230);
            BTN_EXIBIR.Name = "BTN_EXIBIR";
            BTN_EXIBIR.Size = new Size(117, 43);
            BTN_EXIBIR.TabIndex = 26;
            BTN_EXIBIR.Text = "EXIBIR";
            BTN_EXIBIR.UseVisualStyleBackColor = false;
            // 
            // BTN_LIMPAR
            // 
            BTN_LIMPAR.BackColor = SystemColors.HighlightText;
            BTN_LIMPAR.Location = new Point(207, 230);
            BTN_LIMPAR.Name = "BTN_LIMPAR";
            BTN_LIMPAR.Size = new Size(117, 43);
            BTN_LIMPAR.TabIndex = 27;
            BTN_LIMPAR.Text = "LIMPAR";
            BTN_LIMPAR.UseVisualStyleBackColor = false;
            // 
            // BTN_FECHAR
            // 
            BTN_FECHAR.BackColor = SystemColors.HighlightText;
            BTN_FECHAR.Location = new Point(356, 230);
            BTN_FECHAR.Name = "BTN_FECHAR";
            BTN_FECHAR.Size = new Size(117, 43);
            BTN_FECHAR.TabIndex = 28;
            BTN_FECHAR.Text = "FECHAR";
            BTN_FECHAR.UseVisualStyleBackColor = false;
            // 
            // BTN_INFORMACOES_DO_SISTEMA
            // 
            BTN_INFORMACOES_DO_SISTEMA.BackColor = SystemColors.HighlightText;
            BTN_INFORMACOES_DO_SISTEMA.Location = new Point(356, 310);
            BTN_INFORMACOES_DO_SISTEMA.Name = "BTN_INFORMACOES_DO_SISTEMA";
            BTN_INFORMACOES_DO_SISTEMA.Size = new Size(117, 43);
            BTN_INFORMACOES_DO_SISTEMA.TabIndex = 31;
            BTN_INFORMACOES_DO_SISTEMA.Text = "INFORMAÇÕES DO SISTEMA";
            BTN_INFORMACOES_DO_SISTEMA.UseVisualStyleBackColor = false;
            // 
            // BTN_BLOCO_DE_NOTAS
            // 
            BTN_BLOCO_DE_NOTAS.BackColor = SystemColors.HighlightText;
            BTN_BLOCO_DE_NOTAS.Location = new Point(207, 310);
            BTN_BLOCO_DE_NOTAS.Name = "BTN_BLOCO_DE_NOTAS";
            BTN_BLOCO_DE_NOTAS.Size = new Size(117, 43);
            BTN_BLOCO_DE_NOTAS.TabIndex = 30;
            BTN_BLOCO_DE_NOTAS.Text = "BLOCO DE NOTAS";
            BTN_BLOCO_DE_NOTAS.UseVisualStyleBackColor = false;
            BTN_BLOCO_DE_NOTAS.Click += button5_Click;
            // 
            // BTN_CALCULADORA
            // 
            BTN_CALCULADORA.BackColor = SystemColors.HighlightText;
            BTN_CALCULADORA.Location = new Point(59, 310);
            BTN_CALCULADORA.Name = "BTN_CALCULADORA";
            BTN_CALCULADORA.Size = new Size(117, 43);
            BTN_CALCULADORA.TabIndex = 29;
            BTN_CALCULADORA.Text = "CALCULADORA";
            BTN_CALCULADORA.UseVisualStyleBackColor = false;
            // 
            // BTN_GERENCIADOR_DE_TAREFAS
            // 
            BTN_GERENCIADOR_DE_TAREFAS.BackColor = SystemColors.HighlightText;
            BTN_GERENCIADOR_DE_TAREFAS.Location = new Point(356, 359);
            BTN_GERENCIADOR_DE_TAREFAS.Name = "BTN_GERENCIADOR_DE_TAREFAS";
            BTN_GERENCIADOR_DE_TAREFAS.Size = new Size(117, 43);
            BTN_GERENCIADOR_DE_TAREFAS.TabIndex = 34;
            BTN_GERENCIADOR_DE_TAREFAS.Text = "GERENCIADOR DE TAREFAS";
            BTN_GERENCIADOR_DE_TAREFAS.UseVisualStyleBackColor = false;
            // 
            // BTN_PAINEL_DE_CONTROLE
            // 
            BTN_PAINEL_DE_CONTROLE.BackColor = SystemColors.HighlightText;
            BTN_PAINEL_DE_CONTROLE.Location = new Point(207, 359);
            BTN_PAINEL_DE_CONTROLE.Name = "BTN_PAINEL_DE_CONTROLE";
            BTN_PAINEL_DE_CONTROLE.Size = new Size(117, 43);
            BTN_PAINEL_DE_CONTROLE.TabIndex = 33;
            BTN_PAINEL_DE_CONTROLE.Text = "PAINEL DE CONTROLE\r\n";
            BTN_PAINEL_DE_CONTROLE.UseVisualStyleBackColor = false;
            // 
            // BTN_GOOGLE_CRHOME
            // 
            BTN_GOOGLE_CRHOME.BackColor = SystemColors.HighlightText;
            BTN_GOOGLE_CRHOME.Location = new Point(59, 359);
            BTN_GOOGLE_CRHOME.Name = "BTN_GOOGLE_CRHOME";
            BTN_GOOGLE_CRHOME.Size = new Size(117, 43);
            BTN_GOOGLE_CRHOME.TabIndex = 32;
            BTN_GOOGLE_CRHOME.Text = "GOOGLE CRHOME";
            BTN_GOOGLE_CRHOME.UseVisualStyleBackColor = false;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(496, 230);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(345, 169);
            listBox1.TabIndex = 35;
            // 
            // masked_TXT_BOX_CPF
            // 
            masked_TXT_BOX_CPF.Font = new Font("Segoe UI", 15F);
            masked_TXT_BOX_CPF.Location = new Point(207, 27);
            masked_TXT_BOX_CPF.Mask = "###.###.###-##";
            masked_TXT_BOX_CPF.Name = "masked_TXT_BOX_CPF";
            masked_TXT_BOX_CPF.Size = new Size(208, 34);
            masked_TXT_BOX_CPF.TabIndex = 30;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1329, 542);
            Controls.Add(masked_TXT_BOX_CPF);
            Controls.Add(listBox1);
            Controls.Add(BTN_GERENCIADOR_DE_TAREFAS);
            Controls.Add(BTN_PAINEL_DE_CONTROLE);
            Controls.Add(BTN_GOOGLE_CRHOME);
            Controls.Add(BTN_INFORMACOES_DO_SISTEMA);
            Controls.Add(BTN_BLOCO_DE_NOTAS);
            Controls.Add(BTN_CALCULADORA);
            Controls.Add(BTN_FECHAR);
            Controls.Add(BTN_LIMPAR);
            Controls.Add(BTN_EXIBIR);
            Controls.Add(comboBox2);
            Controls.Add(LBL_NATURALIDADE);
            Controls.Add(comboBox1);
            Controls.Add(LBL_SEXO);
            Controls.Add(dateTimePicker1);
            Controls.Add(LBL_DATA_DE_NASCIMENTO);
            Controls.Add(TXT_NAME);
            Controls.Add(LBL_NAME);
            Controls.Add(LBL_CPF);
            Controls.Add(TXT_RM);
            Controls.Add(LBL_RM);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LBL_RM;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox TXT_RM;
        private Label LBL_CPF;
        private TextBox TXT_NAME;
        private Label LBL_NAME;
        private Label LBL_DATA_DE_NASCIMENTO;
        private DateTimePicker dateTimePicker1;
        private Label LBL_SEXO;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label LBL_NATURALIDADE;
        private Button BTN_EXIBIR;
        private Button BTN_LIMPAR;
        private Button BTN_FECHAR;
        private Button BTN_INFORMACOES_DO_SISTEMA;
        private Button BTN_BLOCO_DE_NOTAS;
        private Button BTN_CALCULADORA;
        private Button BTN_GERENCIADOR_DE_TAREFAS;
        private Button BTN_PAINEL_DE_CONTROLE;
        private Button BTN_GOOGLE_CRHOME;
        private ListBox listBox1;
        private MaskedTextBox masked_TXT_BOX_CPF;
    }
}
