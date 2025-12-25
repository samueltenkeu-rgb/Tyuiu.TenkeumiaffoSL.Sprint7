using System.Drawing;
using System.Windows.Forms;

namespace formMain_MTLC
{
    partial class FormAbout
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox pictureBoxAuthor_MTLC;
        private Label labelInfo_MTLC;
        private Button buttonClose_MTLC;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAuthor_MTLC = new PictureBox();
            labelInfo_MTLC = new Label();
            buttonClose_MTLC = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAuthor_MTLC).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAuthor_MTLC
            // 
            pictureBoxAuthor_MTLC.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxAuthor_MTLC.Image = (Image)resources.GetObject("pictureBoxAuthor_MTLC.Image");
            pictureBoxAuthor_MTLC.Location = new Point(20, 20);
            pictureBoxAuthor_MTLC.Name = "pictureBoxAuthor_MTLC";
            pictureBoxAuthor_MTLC.Size = new Size(180, 220);
            pictureBoxAuthor_MTLC.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAuthor_MTLC.TabIndex = 0;
            pictureBoxAuthor_MTLC.TabStop = false;
            // 
            // labelInfo_MTLC
            // 
            labelInfo_MTLC.Font = new Font("Segoe UI", 10F);
            labelInfo_MTLC.Location = new Point(220, 20);
            labelInfo_MTLC.Name = "labelInfo_MTLC";
            labelInfo_MTLC.Size = new Size(430, 265);
            labelInfo_MTLC.TabIndex = 1;
            labelInfo_MTLC.Text = resources.GetString("labelInfo_MTLC.Text");
            // 
            // buttonClose_MTLC
            // 
            buttonClose_MTLC.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_MTLC.Location = new Point(56, 260);
            buttonClose_MTLC.Name = "buttonClose_MTLC";
            buttonClose_MTLC.Size = new Size(100, 30);
            buttonClose_MTLC.TabIndex = 2;
            buttonClose_MTLC.Text = "Закрыть";
            buttonClose_MTLC.Click += buttonClose_MTLC_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 302);
            Controls.Add(pictureBoxAuthor_MTLC);
            Controls.Add(labelInfo_MTLC);
            Controls.Add(buttonClose_MTLC);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAuthor_MTLC).EndInit();
            ResumeLayout(false);
        }
    }
}
