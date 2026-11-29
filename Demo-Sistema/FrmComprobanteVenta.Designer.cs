namespace Demo_Sistema
{
    partial class FrmComprobanteVenta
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
            pnlConsulta = new Panel();
            btnConsultar = new Button();
            nudIdVenta = new NumericUpDown();
            lblIdVenta = new Label();
            pnlConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudIdVenta).BeginInit();
            SuspendLayout();
            // 
            // pnlConsulta
            // 
            pnlConsulta.Controls.Add(btnConsultar);
            pnlConsulta.Controls.Add(nudIdVenta);
            pnlConsulta.Controls.Add(lblIdVenta);
            pnlConsulta.Dock = DockStyle.Top;
            pnlConsulta.Location = new Point(0, 0);
            pnlConsulta.Name = "pnlConsulta";
            pnlConsulta.Size = new Size(787, 46);
            pnlConsulta.TabIndex = 0;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(270, 9);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(150, 28);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Ver comprobante";
            btnConsultar.Click += btnConsultar_Click;
            // 
            // nudIdVenta
            // 
            nudIdVenta.Location = new Point(129, 11);
            nudIdVenta.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudIdVenta.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudIdVenta.Name = "nudIdVenta";
            nudIdVenta.Size = new Size(108, 27);
            nudIdVenta.TabIndex = 1;
            nudIdVenta.TextAlign = HorizontalAlignment.Right;
            nudIdVenta.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblIdVenta
            // 
            lblIdVenta.AutoSize = true;
            lblIdVenta.Location = new Point(28, 18);
            lblIdVenta.Name = "lblIdVenta";
            lblIdVenta.Size = new Size(95, 20);
            lblIdVenta.TabIndex = 0;
            lblIdVenta.Text = "Id de pedido";
            // 
            // FrmComprobanteVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(787, 712);
            Controls.Add(pnlConsulta);
            Name = "FrmComprobanteVenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Comprobante de Venta";
            pnlConsulta.ResumeLayout(false);
            pnlConsulta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudIdVenta).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlConsulta;
        private Button btnConsultar;
        private NumericUpDown nudIdVenta;
        private Label lblIdVenta;
    }
}