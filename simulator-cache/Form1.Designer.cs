namespace simulator_cache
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
            label1 = new Label();
            simulator_paramaters = new GroupBox();
            comboBox5 = new ComboBox();
            comboBox4 = new ComboBox();
            comboBox3 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            fetch_rate = new Label();
            numericUpDown1 = new NumericUpDown();
            groupBox1 = new GroupBox();
            biport = new RadioButton();
            uniport = new RadioButton();
            data_cache_parameters = new GroupBox();
            comboBox9 = new ComboBox();
            comboBox8 = new ComboBox();
            label18 = new Label();
            label17 = new Label();
            instruction_cache_parameters = new GroupBox();
            label9 = new Label();
            comboBox7 = new ComboBox();
            comboBox6 = new ComboBox();
            label16 = new Label();
            label15 = new Label();
            instructions = new GroupBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            results = new GroupBox();
            textBox8 = new TextBox();
            textBox7 = new TextBox();
            textBox6 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            load_file = new Button();
            start_simulation = new Button();
            exit = new Button();
            textBox5 = new TextBox();
            simulator_paramaters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            data_cache_parameters.SuspendLayout();
            instruction_cache_parameters.SuspendLayout();
            instructions.SuspendLayout();
            results.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 40);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // simulator_paramaters
            // 
            simulator_paramaters.Controls.Add(comboBox5);
            simulator_paramaters.Controls.Add(comboBox4);
            simulator_paramaters.Controls.Add(comboBox3);
            simulator_paramaters.Controls.Add(comboBox2);
            simulator_paramaters.Controls.Add(comboBox1);
            simulator_paramaters.Controls.Add(label14);
            simulator_paramaters.Controls.Add(label13);
            simulator_paramaters.Controls.Add(label12);
            simulator_paramaters.Controls.Add(label11);
            simulator_paramaters.Controls.Add(label10);
            simulator_paramaters.Controls.Add(fetch_rate);
            simulator_paramaters.Controls.Add(numericUpDown1);
            simulator_paramaters.Location = new Point(14, 16);
            simulator_paramaters.Margin = new Padding(3, 4, 3, 4);
            simulator_paramaters.Name = "simulator_paramaters";
            simulator_paramaters.Padding = new Padding(3, 4, 3, 4);
            simulator_paramaters.Size = new Size(270, 267);
            simulator_paramaters.TabIndex = 1;
            simulator_paramaters.TabStop = false;
            simulator_paramaters.Text = "Parametri Simulator";
            // 
            // comboBox5
            // 
            comboBox5.FormattingEnabled = true;
            comboBox5.Items.AddRange(new object[] { "1", "2", "4", "8" });
            comboBox5.Location = new Point(203, 193);
            comboBox5.Name = "comboBox5";
            comboBox5.Size = new Size(48, 28);
            comboBox5.TabIndex = 13;
            comboBox5.Text = "4";
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Items.AddRange(new object[] { "5", "10", "15", "20", "50", "100" });
            comboBox4.Location = new Point(203, 159);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(48, 28);
            comboBox4.TabIndex = 12;
            comboBox4.Text = "10";
            // 
            // comboBox3
            // 
            comboBox3.AutoCompleteCustomSource.AddRange(new string[] { "2", "4", "8", "16", "32" });
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "2", "4", "8", "16", "32" });
            comboBox3.Location = new Point(203, 90);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(48, 28);
            comboBox3.TabIndex = 11;
            comboBox3.Text = "4";
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "1", "2", "4", "8" });
            comboBox2.Location = new Point(203, 53);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(48, 28);
            comboBox2.TabIndex = 10;
            comboBox2.Text = "2";
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.AllowDrop = true;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "2", "4", "8" });
            comboBox1.Location = new Point(203, 16);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(48, 28);
            comboBox1.TabIndex = 9;
            comboBox1.Text = "4";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(7, 193);
            label14.Name = "label14";
            label14.Size = new Size(106, 20);
            label14.TabIndex = 6;
            label14.Text = "Nr. SetRegistri:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(2, 159);
            label13.Name = "label13";
            label13.Size = new Size(157, 20);
            label13.TabIndex = 5;
            label13.Text = "N_PEN (miss in cache):";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(2, 125);
            label12.Name = "label12";
            label12.Size = new Size(173, 20);
            label12.TabIndex = 4;
            label12.Text = "Latenta (for hit in cache):";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(2, 90);
            label11.Name = "label11";
            label11.Size = new Size(195, 20);
            label11.TabIndex = 3;
            label11.Text = "Instruction Buffer SIze (IBS): ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(4, 56);
            label10.Name = "label10";
            label10.Size = new Size(182, 20);
            label10.TabIndex = 2;
            label10.Text = "Issue Rate Maxim (IRMax):";
            label10.Click += label10_Click;
            // 
            // fetch_rate
            // 
            fetch_rate.AutoSize = true;
            fetch_rate.Location = new Point(6, 24);
            fetch_rate.Name = "fetch_rate";
            fetch_rate.Size = new Size(111, 20);
            fetch_rate.TabIndex = 1;
            fetch_rate.Text = "Fetch Rate (FR):";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(203, 125);
            numericUpDown1.Margin = new Padding(3, 4, 3, 4);
            numericUpDown1.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(48, 27);
            numericUpDown1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(biport);
            groupBox1.Controls.Add(uniport);
            groupBox1.Controls.Add(data_cache_parameters);
            groupBox1.Controls.Add(instruction_cache_parameters);
            groupBox1.Location = new Point(290, 16);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(542, 267);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Parametri Cache (Mapare Directa)";
            // 
            // biport
            // 
            biport.AutoSize = true;
            biport.Location = new Point(14, 209);
            biport.Margin = new Padding(3, 4, 3, 4);
            biport.Name = "biport";
            biport.Size = new Size(71, 24);
            biport.TabIndex = 3;
            biport.TabStop = true;
            biport.Text = "Biport";
            biport.UseVisualStyleBackColor = true;
            // 
            // uniport
            // 
            uniport.AutoSize = true;
            uniport.Location = new Point(14, 176);
            uniport.Margin = new Padding(3, 4, 3, 4);
            uniport.Name = "uniport";
            uniport.Size = new Size(80, 24);
            uniport.TabIndex = 2;
            uniport.TabStop = true;
            uniport.Text = "Uniport";
            uniport.UseVisualStyleBackColor = true;
            // 
            // data_cache_parameters
            // 
            data_cache_parameters.Controls.Add(comboBox9);
            data_cache_parameters.Controls.Add(comboBox8);
            data_cache_parameters.Controls.Add(label18);
            data_cache_parameters.Controls.Add(label17);
            data_cache_parameters.Location = new Point(272, 29);
            data_cache_parameters.Margin = new Padding(3, 4, 3, 4);
            data_cache_parameters.Name = "data_cache_parameters";
            data_cache_parameters.Padding = new Padding(3, 4, 3, 4);
            data_cache_parameters.Size = new Size(263, 133);
            data_cache_parameters.TabIndex = 1;
            data_cache_parameters.TabStop = false;
            data_cache_parameters.Text = "Data Cache";
            // 
            // comboBox9
            // 
            comboBox9.FormattingEnabled = true;
            comboBox9.Items.AddRange(new object[] { "16", "32", "64", "128", "256", "512", "1024" });
            comboBox9.Location = new Point(141, 69);
            comboBox9.Name = "comboBox9";
            comboBox9.Size = new Size(48, 28);
            comboBox9.TabIndex = 17;
            comboBox9.Text = "64";
            // 
            // comboBox8
            // 
            comboBox8.FormattingEnabled = true;
            comboBox8.Items.AddRange(new object[] { "1", "2", "4", "8", "16" });
            comboBox8.Location = new Point(141, 32);
            comboBox8.Name = "comboBox8";
            comboBox8.Size = new Size(48, 28);
            comboBox8.TabIndex = 16;
            comboBox8.Text = "4";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(26, 69);
            label18.Name = "label18";
            label18.Size = new Size(62, 20);
            label18.TabIndex = 1;
            label18.Text = "Size_DC";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(22, 32);
            label17.Name = "label17";
            label17.Size = new Size(79, 20);
            label17.TabIndex = 0;
            label17.Text = "Block Size:";
            // 
            // instruction_cache_parameters
            // 
            instruction_cache_parameters.Controls.Add(label9);
            instruction_cache_parameters.Controls.Add(comboBox7);
            instruction_cache_parameters.Controls.Add(comboBox6);
            instruction_cache_parameters.Controls.Add(label16);
            instruction_cache_parameters.Controls.Add(label15);
            instruction_cache_parameters.Location = new Point(7, 29);
            instruction_cache_parameters.Margin = new Padding(3, 4, 3, 4);
            instruction_cache_parameters.Name = "instruction_cache_parameters";
            instruction_cache_parameters.Padding = new Padding(3, 4, 3, 4);
            instruction_cache_parameters.Size = new Size(258, 133);
            instruction_cache_parameters.TabIndex = 0;
            instruction_cache_parameters.TabStop = false;
            instruction_cache_parameters.Text = "Instruction Cache";
            instruction_cache_parameters.UseWaitCursor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(171, 24);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.Yes;
            label9.Size = new Size(39, 20);
            label9.TabIndex = 16;
            label9.Text = "FR =";
            label9.UseWaitCursor = true;
            // 
            // comboBox7
            // 
            comboBox7.FormattingEnabled = true;
            comboBox7.Items.AddRange(new object[] { "16", "32", "64", "128", "256", "512", "1024" });
            comboBox7.Location = new Point(117, 58);
            comboBox7.Name = "comboBox7";
            comboBox7.Size = new Size(48, 28);
            comboBox7.TabIndex = 15;
            comboBox7.Text = "64";
            comboBox7.UseWaitCursor = true;
            // 
            // comboBox6
            // 
            comboBox6.FormattingEnabled = true;
            comboBox6.Items.AddRange(new object[] { "2", "4", "8", "16" });
            comboBox6.Location = new Point(117, 19);
            comboBox6.Name = "comboBox6";
            comboBox6.Size = new Size(48, 28);
            comboBox6.TabIndex = 14;
            comboBox6.Text = "4";
            comboBox6.UseWaitCursor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(23, 58);
            label16.Name = "label16";
            label16.Size = new Size(55, 20);
            label16.TabIndex = 1;
            label16.Text = "Size_IC";
            label16.UseWaitCursor = true;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(17, 24);
            label15.Name = "label15";
            label15.Size = new Size(76, 20);
            label15.TabIndex = 0;
            label15.Text = "Block SIze";
            label15.UseWaitCursor = true;
            // 
            // instructions
            // 
            instructions.Controls.Add(textBox4);
            instructions.Controls.Add(textBox3);
            instructions.Controls.Add(textBox2);
            instructions.Controls.Add(textBox1);
            instructions.Controls.Add(label5);
            instructions.Controls.Add(label4);
            instructions.Controls.Add(label3);
            instructions.Controls.Add(label2);
            instructions.Location = new Point(294, 303);
            instructions.Margin = new Padding(3, 4, 3, 4);
            instructions.Name = "instructions";
            instructions.Padding = new Padding(3, 4, 3, 4);
            instructions.Size = new Size(262, 275);
            instructions.TabIndex = 3;
            instructions.TabStop = false;
            instructions.Text = "Instructiuni";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(94, 204);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(114, 27);
            textBox4.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(95, 157);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(114, 27);
            textBox3.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(93, 105);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(114, 27);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(96, 48);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(114, 27);
            textBox1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 204);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 3;
            label5.Text = "Total:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 157);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 2;
            label4.Text = "Branch:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 105);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 1;
            label3.Text = "Store:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 52);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 0;
            label2.Text = "Load:";
            // 
            // results
            // 
            results.Controls.Add(textBox8);
            results.Controls.Add(textBox7);
            results.Controls.Add(textBox6);
            results.Controls.Add(label8);
            results.Controls.Add(label7);
            results.Controls.Add(label6);
            results.Location = new Point(562, 303);
            results.Margin = new Padding(3, 4, 3, 4);
            results.Name = "results";
            results.Padding = new Padding(3, 4, 3, 4);
            results.Size = new Size(270, 275);
            results.TabIndex = 4;
            results.TabStop = false;
            results.Text = "Rezultate";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(139, 176);
            textBox8.Margin = new Padding(3, 4, 3, 4);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(114, 27);
            textBox8.TabIndex = 5;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(141, 124);
            textBox7.Margin = new Padding(3, 4, 3, 4);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(114, 27);
            textBox7.TabIndex = 4;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(139, 68);
            textBox6.Margin = new Padding(3, 4, 3, 4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(114, 27);
            textBox6.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(34, 181);
            label8.Name = "label8";
            label8.Size = new Size(44, 20);
            label8.TabIndex = 2;
            label8.Text = "Ticks:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(29, 124);
            label7.Name = "label7";
            label7.Size = new Size(78, 20);
            label7.TabIndex = 1;
            label7.Text = "Issue Rate:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(29, 69);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 0;
            label6.Text = "One-Cycle:";
            // 
            // load_file
            // 
            load_file.Location = new Point(15, 313);
            load_file.Margin = new Padding(3, 4, 3, 4);
            load_file.Name = "load_file";
            load_file.Size = new Size(123, 39);
            load_file.TabIndex = 5;
            load_file.Text = "Alege Fisier";
            load_file.UseVisualStyleBackColor = true;
            // 
            // start_simulation
            // 
            start_simulation.Location = new Point(18, 415);
            start_simulation.Margin = new Padding(3, 4, 3, 4);
            start_simulation.Name = "start_simulation";
            start_simulation.Size = new Size(120, 83);
            start_simulation.TabIndex = 6;
            start_simulation.Text = "Start Simulare";
            start_simulation.UseVisualStyleBackColor = true;
            // 
            // exit
            // 
            exit.Location = new Point(18, 520);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(120, 39);
            exit.TabIndex = 7;
            exit.Text = "Exit";
            exit.UseVisualStyleBackColor = true;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(21, 365);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(114, 27);
            textBox5.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 627);
            Controls.Add(textBox5);
            Controls.Add(exit);
            Controls.Add(start_simulation);
            Controls.Add(load_file);
            Controls.Add(results);
            Controls.Add(instructions);
            Controls.Add(groupBox1);
            Controls.Add(simulator_paramaters);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Simulator Cache";
            simulator_paramaters.ResumeLayout(false);
            simulator_paramaters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            data_cache_parameters.ResumeLayout(false);
            data_cache_parameters.PerformLayout();
            instruction_cache_parameters.ResumeLayout(false);
            instruction_cache_parameters.PerformLayout();
            instructions.ResumeLayout(false);
            instructions.PerformLayout();
            results.ResumeLayout(false);
            results.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox simulator_paramaters;
        private GroupBox groupBox1;
        private GroupBox data_cache_parameters;
        private GroupBox instruction_cache_parameters;
        private GroupBox instructions;
        private GroupBox results;
        private Button load_file;
        private RadioButton biport;
        private RadioButton uniport;
        private TextBox textBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button start_simulation;
        private Button exit;
        private NumericUpDown numericUpDown1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox8;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label fetch_rate;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private ComboBox comboBox5;
        private ComboBox comboBox4;
        private ComboBox comboBox3;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox9;
        private ComboBox comboBox8;
        private ComboBox comboBox7;
        private ComboBox comboBox6;
        private Label label9;
    }
}
