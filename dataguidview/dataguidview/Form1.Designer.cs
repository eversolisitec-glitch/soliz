namespace dataguidview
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
            btnsalir = new Button();
            btnlimpiar = new Button();
            btnagregar = new Button();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtproducto = new TextBox();
            txtcodigo = new TextBox();
            txtprecio = new TextBox();
            txtcantidad = new TextBox();
            btneliminar = new Button();
            dgvproductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvproductos).BeginInit();
            SuspendLayout();
            // 
            // btnsalir
            // 
            btnsalir.Location = new Point(485, 364);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(80, 26);
            btnsalir.TabIndex = 0;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += button1_Click;
            // 
            // btnlimpiar
            // 
            btnlimpiar.Location = new Point(238, 316);
            btnlimpiar.Name = "btnlimpiar";
            btnlimpiar.Size = new Size(80, 26);
            btnlimpiar.TabIndex = 1;
            btnlimpiar.Text = "Limpiar";
            btnlimpiar.UseVisualStyleBackColor = true;
            btnlimpiar.Click += btnlimpiar_Click;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(104, 316);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(80, 26);
            btnagregar.TabIndex = 2;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 61);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 3;
            label1.Text = "Codigo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 132);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 4;
            label2.Text = "Precio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(322, 132);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 6;
            label4.Text = "Cantidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(321, 61);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 7;
            label5.Text = "Producto";
            // 
            // txtproducto
            // 
            txtproducto.Location = new Point(383, 48);
            txtproducto.Name = "txtproducto";
            txtproducto.Size = new Size(139, 23);
            txtproducto.TabIndex = 8;
            // 
            // txtcodigo
            // 
            txtcodigo.Location = new Point(93, 53);
            txtcodigo.Name = "txtcodigo";
            txtcodigo.Size = new Size(139, 23);
            txtcodigo.TabIndex = 9;
            // 
            // txtprecio
            // 
            txtprecio.Location = new Point(93, 124);
            txtprecio.Name = "txtprecio";
            txtprecio.Size = new Size(139, 23);
            txtprecio.TabIndex = 10;
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(383, 124);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(139, 23);
            txtcantidad.TabIndex = 11;
            // 
            // btneliminar
            // 
            btneliminar.Location = new Point(366, 316);
            btneliminar.Name = "btneliminar";
            btneliminar.Size = new Size(80, 26);
            btneliminar.TabIndex = 12;
            btneliminar.Text = "Eliminar";
            btneliminar.UseVisualStyleBackColor = true;
            btneliminar.Click += btneliminar_Click;
            // 
            // dgvproductos
            // 
            dgvproductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvproductos.Location = new Point(12, 163);
            dgvproductos.Name = "dgvproductos";
            dgvproductos.Size = new Size(544, 135);
            dgvproductos.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(568, 393);
            Controls.Add(dgvproductos);
            Controls.Add(btneliminar);
            Controls.Add(txtcantidad);
            Controls.Add(txtprecio);
            Controls.Add(txtcodigo);
            Controls.Add(txtproducto);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnagregar);
            Controls.Add(btnlimpiar);
            Controls.Add(btnsalir);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Uso de datagripview";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvproductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnsalir;
        private Button btnlimpiar;
        private Button btnagregar;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private TextBox txtproducto;
        private TextBox txtcodigo;
        private TextBox txtprecio;
        private TextBox txtcantidad;
        private Button btneliminar;
        private DataGridView dgvproductos;
    }
}
