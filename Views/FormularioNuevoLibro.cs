using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Views
{
    public class FormularioNuevoLibro : Form
    {
        public string ISBN { get; private set; }
        public string Titulo { get; private set; }
        public string Autor { get; private set; }
        public CategoriaLibro Categoria { get; private set; }

        private TextBox txtISBN, txtTitulo, txtAutor;
        private ComboBox cmbCategoria;
        private Button btnGuardar, btnCancelar;

        public FormularioNuevoLibro()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nuevo Libro";
            this.Size = new Size(350, 270);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int txtX = 110, txtW = 200;

            void Fila(string texto, Control ctrl)
            {
                this.Controls.Add(new Label { Text = texto, Location = new Point(15, y + 3), Size = new Size(95, 20), Font = new Font("Segoe UI", 9) });
                ctrl.Location = new Point(txtX, y);
                ctrl.Size = new Size(txtW, 23);
                ctrl.Font = new Font("Segoe UI", 9);
                this.Controls.Add(ctrl);
                y += 35;
            }

            txtISBN = new TextBox();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            cmbCategoria = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategoria.Items.AddRange(new object[] {
                CategoriaLibro.Ficcion, CategoriaLibro.Maravilloso,
                CategoriaLibro.Tecnico, CategoriaLibro.Infantil
            });
            cmbCategoria.SelectedIndex = 0;

            Fila("ISBN:", txtISBN);
            Fila("Título:", txtTitulo);
            Fila("Autor:", txtAutor);
            Fila("Categoría:", cmbCategoria);

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(txtX, y + 10),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(txtX + 100, y + 10),
                Size = new Size(90, 30),
                DialogResult = DialogResult.Cancel
            };

            btnGuardar.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtISBN.Text) ||
                    string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                    string.IsNullOrWhiteSpace(txtAutor.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ISBN = txtISBN.Text.Trim();
                Titulo = txtTitulo.Text.Trim();
                Autor = txtAutor.Text.Trim();
                Categoria = (CategoriaLibro)cmbCategoria.SelectedItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
        }
    }
}
