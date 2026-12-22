namespace TreeView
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
            tvAsignaturas = new System.Windows.Forms.TreeView();
            txtAsignatura = new TextBox();
            btnAgregar = new Button();
            btnExpandir = new Button();
            btnContraer = new Button();
            lblSeleccion = new Label();
            lblNombre = new Label();
            btnAgregarRaiz = new Button();
            SuspendLayout();
            // 
            // tvAsignaturas
            // 
            tvAsignaturas.Location = new Point(41, 42);
            tvAsignaturas.Name = "tvAsignaturas";
            tvAsignaturas.Size = new Size(337, 329);
            tvAsignaturas.TabIndex = 0;
            // 
            // txtAsignatura
            // 
            txtAsignatura.Location = new Point(407, 77);
            txtAsignatura.Name = "txtAsignatura";
            txtAsignatura.Size = new Size(190, 23);
            txtAsignatura.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(407, 106);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(222, 27);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnExpandir
            // 
            btnExpandir.Location = new Point(407, 139);
            btnExpandir.Name = "btnExpandir";
            btnExpandir.Size = new Size(103, 25);
            btnExpandir.TabIndex = 3;
            btnExpandir.Text = "Expandir";
            btnExpandir.UseVisualStyleBackColor = true;
            btnExpandir.Click += btnExpandir_Click;
            // 
            // btnContraer
            // 
            btnContraer.Location = new Point(516, 139);
            btnContraer.Name = "btnContraer";
            btnContraer.Size = new Size(113, 23);
            btnContraer.TabIndex = 4;
            btnContraer.Text = "Contraer";
            btnContraer.UseVisualStyleBackColor = true;
            btnContraer.Click += btnContraer_Click;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(41, 374);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(188, 15);
            lblSeleccion.TabIndex = 5;
            lblSeleccion.Text = "Elemento seleccionado: (ninguno)";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(407, 59);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre:";
            // 
            // btnAgregarRaiz
            // 
            btnAgregarRaiz.Location = new Point(407, 170);
            btnAgregarRaiz.Name = "btnAgregarRaiz";
            btnAgregarRaiz.Size = new Size(220, 27);
            btnAgregarRaiz.TabIndex = 7;
            btnAgregarRaiz.Text = "Agregar Raiz";
            btnAgregarRaiz.UseVisualStyleBackColor = true;
            btnAgregarRaiz.Click += btnAgregarRaiz_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(679, 430);
            Controls.Add(btnAgregarRaiz);
            Controls.Add(lblNombre);
            Controls.Add(lblSeleccion);
            Controls.Add(btnContraer);
            Controls.Add(btnExpandir);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsignatura);
            Controls.Add(tvAsignaturas);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TreeView tvAsignaturas;
        private TextBox txtAsignatura;
        private Button btnAgregar;
        private Button btnExpandir;
        private Button btnContraer;
        private Label lblSeleccion;
        private Label lblNombre;
        private Button btnAgregarRaiz;
    }
}
