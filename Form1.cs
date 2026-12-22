namespace TreeView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            TreeNode raiz = tvAsignaturas.Nodes.Add("Asignaturas");
            TreeNode programacion = raiz.Nodes.Add("Programación");
            programacion.Nodes.Add("C#");
            programacion.Nodes.Add("Windows Forms");
            TreeNode redes = raiz.Nodes.Add("Redes");
            redes.Nodes.Add("Enrutamiento");
            redes.Nodes.Add("LAN");
            tvAsignaturas.ExpandAll();
            tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
        }

        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            TreeNode? padre = tvAsignaturas.SelectedNode;
            string nombre = txtAsignatura.Text.Trim();

            if (padre == null || nombre == "")
            {
                MessageBox.Show(this, "Selecciona un nodo y escribe un nombre.");
                return;
            }

            padre.Nodes.Add(nombre);
            padre.Expand();
            txtAsignatura.Clear();
        }

        private void btnExpandir_Click(object? sender, EventArgs e)
        {
            tvAsignaturas.ExpandAll();
        }

        private void btnContraer_Click(object? sender, EventArgs e)
        {
            tvAsignaturas.CollapseAll();
        }

        private void tvAsignaturas_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node != null)
                lblSeleccion.Text = "Elemento seleccionado: " + e.Node.Text;
        }

        private void btnAgregarRaiz_Click(object sender, EventArgs e)
        {
            tvAsignaturas.Nodes.Add(txtAsignatura.Text.Trim());
            txtAsignatura.Clear();
        }
    }
}

