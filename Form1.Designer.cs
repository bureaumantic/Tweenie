namespace Tweenie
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            NumKeyframes = new Label();
            numKeyframesEntry = new TextBox();
            StartLabel = new Label();
            StartEntry = new TextBox();
            Factor = new Label();
            FactorEntry = new TextBox();
            Increase = new RadioButton();
            Decrease = new RadioButton();
            Calculate = new Button();
            Output = new TextBox();
            FirstInc = new Label();
            FirstIncEntry = new TextBox();
            SuspendLayout();
            // 
            // NumKeyframes
            // 
            NumKeyframes.AutoSize = true;
            NumKeyframes.Location = new Point(12, 9);
            NumKeyframes.Name = "NumKeyframes";
            NumKeyframes.Size = new Size(154, 20);
            NumKeyframes.TabIndex = 0;
            NumKeyframes.Text = "Number of Keyframes";
            // 
            // numKeyframesEntry
            // 
            numKeyframesEntry.Location = new Point(172, 6);
            numKeyframesEntry.Name = "numKeyframesEntry";
            numKeyframesEntry.Size = new Size(48, 27);
            numKeyframesEntry.TabIndex = 1;
            numKeyframesEntry.Text = "4";
            // 
            // StartLabel
            // 
            StartLabel.AutoSize = true;
            StartLabel.Location = new Point(12, 39);
            StartLabel.Name = "StartLabel";
            StartLabel.Size = new Size(101, 20);
            StartLabel.TabIndex = 2;
            StartLabel.Text = "Starting Value";
            // 
            // StartEntry
            // 
            StartEntry.Location = new Point(119, 36);
            StartEntry.Name = "StartEntry";
            StartEntry.Size = new Size(101, 27);
            StartEntry.TabIndex = 3;
            StartEntry.Text = "0";
            // 
            // Factor
            // 
            Factor.AutoSize = true;
            Factor.Location = new Point(226, 6);
            Factor.Name = "Factor";
            Factor.Size = new Size(49, 20);
            Factor.TabIndex = 4;
            Factor.Text = "Factor";
            // 
            // FactorEntry
            // 
            FactorEntry.Location = new Point(281, 3);
            FactorEntry.Name = "FactorEntry";
            FactorEntry.Size = new Size(48, 27);
            FactorEntry.TabIndex = 5;
            FactorEntry.Text = "0.5";
            // 
            // Increase
            // 
            Increase.AutoSize = true;
            Increase.Checked = true;
            Increase.Location = new Point(337, 5);
            Increase.Name = "Increase";
            Increase.Size = new Size(84, 24);
            Increase.TabIndex = 6;
            Increase.TabStop = true;
            Increase.Text = "Increase";
            Increase.UseVisualStyleBackColor = true;
            Increase.CheckedChanged += Increase_CheckedChanged;
            // 
            // Decrease
            // 
            Decrease.AutoSize = true;
            Decrease.Location = new Point(427, 5);
            Decrease.Name = "Decrease";
            Decrease.Size = new Size(91, 24);
            Decrease.TabIndex = 7;
            Decrease.Text = "Decrease";
            Decrease.UseVisualStyleBackColor = true;
            Decrease.CheckedChanged += Decrease_CheckedChanged;
            // 
            // Calculate
            // 
            Calculate.Location = new Point(446, 33);
            Calculate.Name = "Calculate";
            Calculate.Size = new Size(72, 29);
            Calculate.TabIndex = 8;
            Calculate.Text = "Math!";
            Calculate.UseVisualStyleBackColor = true;
            Calculate.Click += Calculate_Click;
            // 
            // Output
            // 
            Output.Location = new Point(12, 72);
            Output.Multiline = true;
            Output.Name = "Output";
            Output.ScrollBars = ScrollBars.Vertical;
            Output.Size = new Size(519, 366);
            Output.TabIndex = 9;
            // 
            // FirstInc
            // 
            FirstInc.AutoSize = true;
            FirstInc.Location = new Point(226, 39);
            FirstInc.Name = "FirstInc";
            FirstInc.Size = new Size(59, 20);
            FirstInc.TabIndex = 10;
            FirstInc.Text = "First Inc";
            // 
            // FirstIncEntry
            // 
            FirstIncEntry.Location = new Point(291, 35);
            FirstIncEntry.Name = "FirstIncEntry";
            FirstIncEntry.Size = new Size(74, 27);
            FirstIncEntry.TabIndex = 11;
            FirstIncEntry.Text = "50";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 450);
            Controls.Add(FirstIncEntry);
            Controls.Add(FirstInc);
            Controls.Add(Output);
            Controls.Add(Calculate);
            Controls.Add(Decrease);
            Controls.Add(Increase);
            Controls.Add(FactorEntry);
            Controls.Add(Factor);
            Controls.Add(StartEntry);
            Controls.Add(StartLabel);
            Controls.Add(numKeyframesEntry);
            Controls.Add(NumKeyframes);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Tweenie";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NumKeyframes;
        private TextBox numKeyframesEntry;
        private Label StartLabel;
        private TextBox StartEntry;
        private Label Factor;
        private TextBox FactorEntry;
        private RadioButton Increase;
        private RadioButton Decrease;
        private Button Calculate;
        private TextBox Output;
        private Label FirstInc;
        private TextBox FirstIncEntry;
    }
}
