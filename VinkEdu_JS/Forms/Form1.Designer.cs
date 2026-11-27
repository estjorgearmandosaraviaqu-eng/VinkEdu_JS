namespace VinkEdu_JS
{
    partial class LoginForm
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
            panelLogin = new Panel();
            btnIniciarSesion = new Button();
            txtContrasena = new TextBox();
            lblContrasena = new Label();
            lblDescripcion = new Label();
            lblBienvenida = new Label();
            txtUsuario = new TextBox();
            lblUsuario = new Label();
            lblLogo = new Label();
            lblSubtitulo = new Label();
            lblPie = new Label();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.White;
            panelLogin.Controls.Add(btnIniciarSesion);
            panelLogin.Controls.Add(txtContrasena);
            panelLogin.Controls.Add(lblContrasena);
            panelLogin.Controls.Add(lblDescripcion);
            panelLogin.Controls.Add(lblBienvenida);
            panelLogin.Controls.Add(txtUsuario);
            panelLogin.Controls.Add(lblUsuario);
            panelLogin.Location = new Point(340, 75);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(420, 520);
            panelLogin.TabIndex = 0;
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.BackColor = Color.SeaGreen;
            btnIniciarSesion.ForeColor = Color.White;
            btnIniciarSesion.Location = new Point(75, 409);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(260, 45);
            btnIniciarSesion.TabIndex = 3;
            btnIniciarSesion.Text = "INICIAR SESIÓN";
            btnIniciarSesion.UseVisualStyleBackColor = false;
            btnIniciarSesion.Click += this.btnIniciarSesion_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.WhiteSmoke;
            txtContrasena.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContrasena.Location = new Point(48, 299);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(330, 31);
            txtContrasena.TabIndex = 6;
            txtContrasena.TextChanged += this.txtContrasena_TextChanged;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContrasena.ForeColor = Color.DarkGreen;
            lblContrasena.Location = new Point(48, 273);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(99, 23);
            lblContrasena.TabIndex = 3;
            lblContrasena.Text = "Contraseña";
            lblContrasena.Click += this.label1_Click_1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescripcion.ForeColor = Color.DimGray;
            lblDescripcion.Location = new Point(75, 65);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(270, 20);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Ingresa tus credenciales administrativas";
            lblDescripcion.Click += this.lblDescripcion_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = Color.DarkGreen;
            lblBienvenida.Location = new Point(110, 19);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(200, 46);
            lblBienvenida.TabIndex = 3;
            lblBienvenida.Text = "Bienvenido";
            lblBienvenida.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.WhiteSmoke;
            txtUsuario.Font = new Font("Segoe UI", 11F);
            txtUsuario.Location = new Point(48, 208);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(330, 32);
            txtUsuario.TabIndex = 5;
            txtUsuario.TextChanged += this.textBox1_TextChanged;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.DarkGreen;
            lblUsuario.Location = new Point(48, 182);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(157, 23);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Correo electrónico";
            lblUsuario.Click += this.label1_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.DarkGreen;
            lblLogo.Location = new Point(111, 45);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(196, 60);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "VinkEdu";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.SeaGreen;
            lblSubtitulo.Location = new Point(60, 105);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(233, 17);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "FUNDACIÓN EDUCAR PARA LA VIDA";
            // 
            // lblPie
            // 
            lblPie.AutoSize = true;
            lblPie.ForeColor = Color.DimGray;
            lblPie.Location = new Point(807, 624);
            lblPie.Name = "lblPie";
            lblPie.Size = new Size(263, 20);
            lblPie.TabIndex = 3;
            lblPie.Text = "VinkEdu © 2026 - Panel administrativo";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(1082, 653);
            Controls.Add(lblPie);
            Controls.Add(lblLogo);
            Controls.Add(lblSubtitulo);
            Controls.Add(panelLogin);
            ForeColor = Color.Gray;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VinkEdu - Inicio de sesión";
            Load += Form1_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelLogin;
        private Label lblLogo;
        private Label lblSubtitulo;
        private Label lblBienvenida;
        private Label lblDescripcion;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private Button btnIniciarSesion;
        private TextBox txtContrasena;
        private Label lblPie;
    }
}
