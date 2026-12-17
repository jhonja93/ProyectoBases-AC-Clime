namespace CapaPresentacion
{
    partial class Principal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grilla = new System.Windows.Forms.TableLayoutPanel();
            this.lblconexion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(120, 85, 45);
            this.lblTitulo.Height = 56;
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "AC-Clima · Control del taller";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grilla (3 x 3 botones, se agregan en Principal.cs)
            //
            this.grilla.ColumnCount = 3;
            this.grilla.RowCount = 3;
            for (int i = 0; i < 3; i++)
            {
                this.grilla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
                this.grilla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            }
            this.grilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilla.Name = "grilla";
            this.grilla.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            //
            // lblconexion
            //
            this.lblconexion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblconexion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblconexion.ForeColor = System.Drawing.Color.DimGray;
            this.lblconexion.Height = 28;
            this.lblconexion.Name = "lblconexion";
            this.lblconexion.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblconexion.Text = "Conectando...";
            this.lblconexion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // Principal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(235, 222, 200);
            this.ClientSize = new System.Drawing.Size(760, 600);
            this.Controls.Add(this.grilla);
            this.Controls.Add(this.lblconexion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AC-Clima";
            this.Load += new System.EventHandler(this.Principal_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TableLayoutPanel grilla;
        private System.Windows.Forms.Label lblconexion;
    }
}
