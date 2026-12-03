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
            cbSetRegistri = new ComboBox();
            cbN_PEN = new ComboBox();
            cbInstructionBufferSize = new ComboBox();
            cbIssueRate = new ComboBox();
            cbFetchRate = new ComboBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            fetch_rate = new Label();
            numLatency = new NumericUpDown();
            groupBox1 = new GroupBox();
            biport = new RadioButton();
            uniport = new RadioButton();
            data_cache_parameters = new GroupBox();
            cbDataCacheSize = new ComboBox();
            cbDataCacheBlockSize = new ComboBox();
            label18 = new Label();
            label17 = new Label();
            instruction_cache_parameters = new GroupBox();
            label9 = new Label();
            cbInstructionCacheSize = new ComboBox();
            cbInstructionCacheBlockSize = new ComboBox();
            label16 = new Label();
            label15 = new Label();
            instructions = new GroupBox();
            txtTotal = new TextBox();
            txtBranch = new TextBox();
            txtStore = new TextBox();
            txtLoad = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            results = new GroupBox();
            txtTicks = new TextBox();
            txtIssueRate = new TextBox();
            txtOneCycle = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            load_file = new Button();
            start_simulation = new Button();
            exit = new Button();
            loadedFileName = new TextBox();
            simulator_paramaters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLatency).BeginInit();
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
            simulator_paramaters.Controls.Add(cbSetRegistri);
            simulator_paramaters.Controls.Add(cbN_PEN);
            simulator_paramaters.Controls.Add(cbInstructionBufferSize);
            simulator_paramaters.Controls.Add(cbIssueRate);
            simulator_paramaters.Controls.Add(cbFetchRate);
            simulator_paramaters.Controls.Add(label14);
            simulator_paramaters.Controls.Add(label13);
            simulator_paramaters.Controls.Add(label12);
            simulator_paramaters.Controls.Add(label11);
            simulator_paramaters.Controls.Add(label10);
            simulator_paramaters.Controls.Add(fetch_rate);
            simulator_paramaters.Controls.Add(numLatency);
            simulator_paramaters.Location = new Point(14, 16);
            simulator_paramaters.Margin = new Padding(3, 4, 3, 4);
            simulator_paramaters.Name = "simulator_paramaters";
            simulator_paramaters.Padding = new Padding(3, 4, 3, 4);
            simulator_paramaters.Size = new Size(270, 267);
            simulator_paramaters.TabIndex = 1;
            simulator_paramaters.TabStop = false;
            simulator_paramaters.Text = "Parametri Simulator";
            // 
            // cbSetRegistri
            // 
            cbSetRegistri.FormattingEnabled = true;
            cbSetRegistri.Items.AddRange(new object[] { "1", "2", "4", "8" });
            cbSetRegistri.Location = new Point(203, 193);
            cbSetRegistri.Name = "cbSetRegistri";
            cbSetRegistri.Size = new Size(48, 28);
            cbSetRegistri.TabIndex = 13;
            cbSetRegistri.Text = "4";
            // 
            // cbN_PEN
            // 
            cbN_PEN.FormattingEnabled = true;
            cbN_PEN.Items.AddRange(new object[] { "5", "10", "15", "20", "50", "100" });
            cbN_PEN.Location = new Point(203, 159);
            cbN_PEN.Name = "cbN_PEN";
            cbN_PEN.Size = new Size(48, 28);
            cbN_PEN.TabIndex = 12;
            cbN_PEN.Text = "10";
            // 
            // cbInstructionBufferSize
            // 
            cbInstructionBufferSize.AutoCompleteCustomSource.AddRange(new string[] { "2", "4", "8", "16", "32" });
            cbInstructionBufferSize.FormattingEnabled = true;
            cbInstructionBufferSize.Items.AddRange(new object[] { "2", "4", "8", "16", "32" });
            cbInstructionBufferSize.Location = new Point(203, 90);
            cbInstructionBufferSize.Name = "cbInstructionBufferSize";
            cbInstructionBufferSize.Size = new Size(48, 28);
            cbInstructionBufferSize.TabIndex = 11;
            cbInstructionBufferSize.Text = "4";
            // 
            // cbIssueRate
            // 
            cbIssueRate.FormattingEnabled = true;
            cbIssueRate.Items.AddRange(new object[] { "1", "2", "4", "8" });
            cbIssueRate.Location = new Point(203, 53);
            cbIssueRate.Name = "cbIssueRate";
            cbIssueRate.Size = new Size(48, 28);
            cbIssueRate.TabIndex = 10;
            cbIssueRate.Text = "2";
            // 
            // cbFetchRate
            // 
            cbFetchRate.AllowDrop = true;
            cbFetchRate.FormattingEnabled = true;
            cbFetchRate.Items.AddRange(new object[] { "2", "4", "8" });
            cbFetchRate.Location = new Point(203, 16);
            cbFetchRate.Name = "cbFetchRate";
            cbFetchRate.Size = new Size(48, 28);
            cbFetchRate.TabIndex = 9;
            cbFetchRate.Text = "4";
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
            // numLatency
            // 
            numLatency.Location = new Point(203, 123);
            numLatency.Margin = new Padding(3, 4, 3, 4);
            numLatency.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numLatency.Name = "numLatency";
            numLatency.Size = new Size(48, 27);
            numLatency.TabIndex = 0;
            numLatency.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
            biport.Text = "Biport";
            biport.UseVisualStyleBackColor = true;
            // 
            // uniport
            // 
            uniport.AutoSize = true;
            uniport.Checked = true;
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
            data_cache_parameters.Controls.Add(cbDataCacheSize);
            data_cache_parameters.Controls.Add(cbDataCacheBlockSize);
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
            // cbDataCacheSize
            // 
            cbDataCacheSize.FormattingEnabled = true;
            cbDataCacheSize.Items.AddRange(new object[] { "16", "32", "64", "128", "256", "512", "1024" });
            cbDataCacheSize.Location = new Point(141, 69);
            cbDataCacheSize.Name = "cbDataCacheSize";
            cbDataCacheSize.Size = new Size(48, 28);
            cbDataCacheSize.TabIndex = 17;
            cbDataCacheSize.Text = "64";
            // 
            // cbDataCacheBlockSize
            // 
            cbDataCacheBlockSize.FormattingEnabled = true;
            cbDataCacheBlockSize.Items.AddRange(new object[] { "1", "2", "4", "8", "16" });
            cbDataCacheBlockSize.Location = new Point(141, 32);
            cbDataCacheBlockSize.Name = "cbDataCacheBlockSize";
            cbDataCacheBlockSize.Size = new Size(48, 28);
            cbDataCacheBlockSize.TabIndex = 16;
            cbDataCacheBlockSize.Text = "4";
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
            instruction_cache_parameters.Controls.Add(cbInstructionCacheSize);
            instruction_cache_parameters.Controls.Add(cbInstructionCacheBlockSize);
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
            // cbInstructionCacheSize
            // 
            cbInstructionCacheSize.FormattingEnabled = true;
            cbInstructionCacheSize.Items.AddRange(new object[] { "16", "32", "64", "128", "256", "512", "1024" });
            cbInstructionCacheSize.Location = new Point(117, 58);
            cbInstructionCacheSize.Name = "cbInstructionCacheSize";
            cbInstructionCacheSize.Size = new Size(48, 28);
            cbInstructionCacheSize.TabIndex = 15;
            cbInstructionCacheSize.Text = "64";
            cbInstructionCacheSize.UseWaitCursor = true;
            // 
            // cbInstructionCacheBlockSize
            // 
            cbInstructionCacheBlockSize.Enabled = false;
            cbInstructionCacheBlockSize.FormattingEnabled = true;
            cbInstructionCacheBlockSize.Items.AddRange(new object[] { "2", "4", "8", "16" });
            cbInstructionCacheBlockSize.Location = new Point(117, 19);
            cbInstructionCacheBlockSize.Name = "cbInstructionCacheBlockSize";
            cbInstructionCacheBlockSize.Size = new Size(48, 28);
            cbInstructionCacheBlockSize.TabIndex = 14;
            cbInstructionCacheBlockSize.UseWaitCursor = true;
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
            instructions.Controls.Add(txtTotal);
            instructions.Controls.Add(txtBranch);
            instructions.Controls.Add(txtStore);
            instructions.Controls.Add(txtLoad);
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
            // txtTotal
            // 
            txtTotal.Location = new Point(94, 204);
            txtTotal.Margin = new Padding(3, 4, 3, 4);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(114, 27);
            txtTotal.TabIndex = 6;
            // 
            // txtBranch
            // 
            txtBranch.Location = new Point(95, 157);
            txtBranch.Margin = new Padding(3, 4, 3, 4);
            txtBranch.Name = "txtBranch";
            txtBranch.ReadOnly = true;
            txtBranch.Size = new Size(114, 27);
            txtBranch.TabIndex = 5;
            // 
            // txtStore
            // 
            txtStore.Location = new Point(96, 102);
            txtStore.Margin = new Padding(3, 4, 3, 4);
            txtStore.Name = "txtStore";
            txtStore.ReadOnly = true;
            txtStore.Size = new Size(114, 27);
            txtStore.TabIndex = 4;
            // 
            // txtLoad
            // 
            txtLoad.Location = new Point(96, 48);
            txtLoad.Margin = new Padding(3, 4, 3, 4);
            txtLoad.Name = "txtLoad";
            txtLoad.ReadOnly = true;
            txtLoad.Size = new Size(114, 27);
            txtLoad.TabIndex = 0;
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
            results.Controls.Add(txtTicks);
            results.Controls.Add(txtIssueRate);
            results.Controls.Add(txtOneCycle);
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
            // txtTicks
            // 
            txtTicks.Location = new Point(139, 176);
            txtTicks.Margin = new Padding(3, 4, 3, 4);
            txtTicks.Name = "txtTicks";
            txtTicks.ReadOnly = true;
            txtTicks.Size = new Size(114, 27);
            txtTicks.TabIndex = 5;
            // 
            // txtIssueRate
            // 
            txtIssueRate.Location = new Point(141, 124);
            txtIssueRate.Margin = new Padding(3, 4, 3, 4);
            txtIssueRate.Name = "txtIssueRate";
            txtIssueRate.ReadOnly = true;
            txtIssueRate.Size = new Size(114, 27);
            txtIssueRate.TabIndex = 4;
            // 
            // txtOneCycle
            // 
            txtOneCycle.Location = new Point(139, 68);
            txtOneCycle.Margin = new Padding(3, 4, 3, 4);
            txtOneCycle.Name = "txtOneCycle";
            txtOneCycle.ReadOnly = true;
            txtOneCycle.Size = new Size(114, 27);
            txtOneCycle.TabIndex = 3;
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
            // loadedFileName
            // 
            loadedFileName.Location = new Point(21, 365);
            loadedFileName.Margin = new Padding(3, 4, 3, 4);
            loadedFileName.Name = "loadedFileName";
            loadedFileName.ReadOnly = true;
            loadedFileName.Size = new Size(114, 27);
            loadedFileName.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 627);
            Controls.Add(loadedFileName);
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
            ((System.ComponentModel.ISupportInitialize)numLatency).EndInit();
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
        private TextBox txtLoad;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button start_simulation;
        private Button exit;
        private NumericUpDown numLatency;
        private TextBox txtTotal;
        private TextBox txtBranch;
        private TextBox txtStore;
        private TextBox txtTicks;
        private TextBox txtIssueRate;
        private TextBox txtOneCycle;
        private TextBox loadedFileName;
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
        private ComboBox cbSetRegistri;
        private ComboBox cbN_PEN;
        private ComboBox cbInstructionBufferSize;
        private ComboBox cbIssueRate;
        private ComboBox cbFetchRate;
        private ComboBox cbDataCacheSize;
        private ComboBox cbDataCacheBlockSize;
        private ComboBox cbInstructionCacheSize;
        private ComboBox cbInstructionCacheBlockSize;
        private Label label9;
    }
}
