namespace P006_Simulador_Ambiental
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtTemperatura = new System.Windows.Forms.TextBox();
            this.txtVoltaje = new System.Windows.Forms.TextBox();
            this.txtHumedad = new System.Windows.Forms.TextBox();
            this.lblTempEstado = new System.Windows.Forms.Label();
            this.lblVoltEstado = new System.Windows.Forms.Label();
            this.lblHumedadEstado = new System.Windows.Forms.Label();
            this.picImagenOk = new System.Windows.Forms.PictureBox();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.txtEstadoGeneral = new System.Windows.Forms.TextBox();
            this.picImagePeligro = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picImagenOk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagePeligro)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTemperatura
            // 
            this.txtTemperatura.Location = new System.Drawing.Point(35, 63);
            this.txtTemperatura.Name = "txtTemperatura";
            this.txtTemperatura.Size = new System.Drawing.Size(237, 22);
            this.txtTemperatura.TabIndex = 0;
            // 
            // txtVoltaje
            // 
            this.txtVoltaje.Location = new System.Drawing.Point(35, 122);
            this.txtVoltaje.Name = "txtVoltaje";
            this.txtVoltaje.Size = new System.Drawing.Size(237, 22);
            this.txtVoltaje.TabIndex = 1;
            // 
            // txtHumedad
            // 
            this.txtHumedad.Location = new System.Drawing.Point(35, 186);
            this.txtHumedad.Name = "txtHumedad";
            this.txtHumedad.Size = new System.Drawing.Size(237, 22);
            this.txtHumedad.TabIndex = 2;
            // 
            // lblTempEstado
            // 
            this.lblTempEstado.AutoSize = true;
            this.lblTempEstado.Location = new System.Drawing.Point(104, 31);
            this.lblTempEstado.Name = "lblTempEstado";
            this.lblTempEstado.Size = new System.Drawing.Size(119, 16);
            this.lblTempEstado.TabIndex = 3;
            this.lblTempEstado.Text = "Temperatura en °C";
            // 
            // lblVoltEstado
            // 
            this.lblVoltEstado.AutoSize = true;
            this.lblVoltEstado.Location = new System.Drawing.Point(113, 103);
            this.lblVoltEstado.Name = "lblVoltEstado";
            this.lblVoltEstado.Size = new System.Drawing.Size(79, 16);
            this.lblVoltEstado.TabIndex = 4;
            this.lblVoltEstado.Text = "Voltaje en V";
            // 
            // lblHumedadEstado
            // 
            this.lblHumedadEstado.AutoSize = true;
            this.lblHumedadEstado.Location = new System.Drawing.Point(104, 167);
            this.lblHumedadEstado.Name = "lblHumedadEstado";
            this.lblHumedadEstado.Size = new System.Drawing.Size(100, 16);
            this.lblHumedadEstado.TabIndex = 5;
            this.lblHumedadEstado.Text = "Humedad en %";
            // 
            // picImagenOk
            // 
            this.picImagenOk.Image = ((System.Drawing.Image)(resources.GetObject("picImagenOk.Image")));
            this.picImagenOk.Location = new System.Drawing.Point(336, 31);
            this.picImagenOk.Name = "picImagenOk";
            this.picImagenOk.Size = new System.Drawing.Size(275, 173);
            this.picImagenOk.TabIndex = 6;
            this.picImagenOk.TabStop = false;
            // 
            // btnVerificar
            // 
            this.btnVerificar.Location = new System.Drawing.Point(138, 277);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(297, 55);
            this.btnVerificar.TabIndex = 7;
            this.btnVerificar.Text = "Verificar condiciones";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
            // 
            // txtEstadoGeneral
            // 
            this.txtEstadoGeneral.Location = new System.Drawing.Point(336, 227);
            this.txtEstadoGeneral.Name = "txtEstadoGeneral";
            this.txtEstadoGeneral.Size = new System.Drawing.Size(269, 22);
            this.txtEstadoGeneral.TabIndex = 8;
            // 
            // picImagePeligro
            // 
            this.picImagePeligro.Image = ((System.Drawing.Image)(resources.GetObject("picImagePeligro.Image")));
            this.picImagePeligro.Location = new System.Drawing.Point(397, 31);
            this.picImagePeligro.Name = "picImagePeligro";
            this.picImagePeligro.Size = new System.Drawing.Size(275, 173);
            this.picImagePeligro.TabIndex = 9;
            this.picImagePeligro.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 450);
            this.Controls.Add(this.picImagePeligro);
            this.Controls.Add(this.txtEstadoGeneral);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.picImagenOk);
            this.Controls.Add(this.lblHumedadEstado);
            this.Controls.Add(this.lblVoltEstado);
            this.Controls.Add(this.lblTempEstado);
            this.Controls.Add(this.txtHumedad);
            this.Controls.Add(this.txtVoltaje);
            this.Controls.Add(this.txtTemperatura);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picImagenOk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagePeligro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTemperatura;
        private System.Windows.Forms.TextBox txtVoltaje;
        private System.Windows.Forms.TextBox txtHumedad;
        private System.Windows.Forms.Label lblTempEstado;
        private System.Windows.Forms.Label lblVoltEstado;
        private System.Windows.Forms.Label lblHumedadEstado;
        private System.Windows.Forms.PictureBox picImagenOk;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.TextBox txtEstadoGeneral;
        private System.Windows.Forms.PictureBox picImagePeligro;
    }
}

