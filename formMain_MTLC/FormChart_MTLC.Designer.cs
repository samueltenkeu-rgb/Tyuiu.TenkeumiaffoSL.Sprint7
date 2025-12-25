using System.Windows.Forms;

namespace formMain_MTLC
{
    partial class FormChart_MTLC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            ClientSize = new System.Drawing.Size(900, 500);
            Text = "График";
            DoubleBuffered = true; // ⭐ ОБЯЗАТЕЛЬНО
            Paint += FormChart_MTLC_Paint;

            ResumeLayout(false);
        }
    }
}
