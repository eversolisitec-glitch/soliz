namespace dataguidview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvproductos.Columns.Add("codigo", "Codigo");
            dgvproductos.Columns.Add("producto", "Preoducto");
            dgvproductos.Columns.Add("precio", "Precio");
            dgvproductos.Columns.Add("cantidad", "Cantidad");
            dgvproductos.Columns.Add("total", "Total");
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (txtcodigo.Text == "" || txtproducto.Text == "" || txtprecio.Text == "" || txtcantidad.Text == "")
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            double precio = double.Parse(txtprecio.Text);
            int cantidad = int.Parse(txtcantidad.Text);

            double total = precio * cantidad;

            dgvproductos.Rows.Add(txtcodigo.Text, txtproducto.Text, precio,cantidad,total );
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtcantidad.Clear();
            txtcodigo.Clear();
            txtprecio.Clear();
            txtproducto.Clear();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dgvproductos.SelectedRows.Count > 0)
            {
                dgvproductos.Rows.RemoveAt(dgvproductos.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una fila para eliminar.", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
