using System;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Views
{
    public class FormularioNuevoSocio : Form
    {
        public string DNI { get; private set; }
        public string NombreCompleto { get; private set; }
        public string Email { get; private set; }
        public TipoSocio Tipo { get; private set; }

        private TextBox txtDNI, txtNombre, txtEmail;
        private ComboBox cmbTipo;
        private Button btnGuardar, btnCancelar;

        public FormularioNuevoSocio()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Nuevo Socio";
            this.Size = new Size(350, 270);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int lblW = 100, txtX = 110, txtW = 200;

            void Fila(string texto, Control ctrl)
            {
                this.Controls.Add(new Label { Text = texto, Location = new Point(15, y + 3), Size = new Size(lblW, 20), Font = new Font("Segoe UI", 9) });
                ctrl.Location = new Point(txtX, y);
                ctrl.Size = new Size(txtW, 23);
                ctrl.Font = new Font("Segoe UI", 9);
                this.Controls.Add(ctrl);
                y += 35;
            }

            txtDNI = new TextBox();
            txtNombre = new TextBox();
            txtEmail = new TextBox();
            cmbTipo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTipo.Items.AddRange(new object[] { TipoSocio.Estandar, TipoSocio.Premium, TipoSocio.Estudiante });
            cmbTipo.SelectedIndex = 0;

            Fila("DNI:", txtDNI);
            Fila("Nombre:", txtNombre);
            Fila("Email:", txtEmail);
            Fila("Tipo:", cmbTipo);

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(txtX, y + 10),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.None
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
                if (string.IsNullOrWhiteSpace(txtDNI.Text) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DNI = txtDNI.Text.Trim();
                NombreCompleto = txtNombre.Text.Trim();
                Email = txtEmail.Text.Trim();
                Tipo = (TipoSocio)cmbTipo.SelectedItem;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
        }
    }
}
