namespace VS26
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
            start = new Button();
            data = new TextBox();
            res = new ListBox();
            SuspendLayout();
            // 
            // start
            // 
            start.Location = new Point(163, 44);
            start.Name = "start";
            start.Size = new Size(94, 29);
            start.TabIndex = 0;
            start.Text = "Start";
            start.UseVisualStyleBackColor = true;
            start.Click += start_Click;
            // 
            // data
            // 
            data.Location = new Point(132, 11);
            data.Name = "data";
            data.Size = new Size(125, 27);
            data.TabIndex = 1;
            data.TextChanged += data_TextChanged;
            // 
            // res
            // 
            res.FormattingEnabled = true;
            res.Location = new Point(123, 123);
            res.Name = "res";
            res.Size = new Size(134, 104);
            res.TabIndex = 2;
            res.SelectedIndexChanged += res_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(res);
            Controls.Add(data);
            Controls.Add(start);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button start;
        private TextBox data;
        private ListBox res;
    }
}
