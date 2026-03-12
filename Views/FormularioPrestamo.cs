using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BibliotecaFinal.Controllers;
using BibliotecaFinal.Models.Entities;

namespace BibliotecaFinal.Views
{
    public class FormularioPrestamo : Form
    {
        private readonly PrestamoController _controller;

        // Controles - Socio
        private Label lblTitulo;
        private GroupBox grpSocio;
        private Label lblDNI;
        private TextBox txtDNI;
        private Button btnBuscarSocio;
        private Button btnNuevoSocio;
        private Label lblInfoSocio;

        // Controles - Libros
        private GroupBox grpLibros;
        private Label lblISBN;
        private TextBox txtISBN;
        private Button btnAgregarLibro;
        private Button btnNuevoLibro;
        private ListBox lstLibros;
        private Label lblInfoLibros;

        // Controles - Confirmar
        private Button btnConfirmar;
        private Button btnLimpiar;
        private Label lblEstado;

        // Estado interno
        private Socio _socioActual;
        private readonly List<string> _isbnAgregados = new List<string>();

        public FormularioPrestamo(PrestamoController controller)
        {
            _controller = controller;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Gestión de Biblioteca - Nuevo Préstamo";
            this.Size = new Size(620, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            // Título
            lblTitulo = new Label
            {
                Text = "📚 Nuevo Préstamo",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 15),
                Size = new Size(400, 35),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // === GRUPO SOCIO ===
            grpSocio = new GroupBox
            {
                Text = "Paso 1: Socio",
                Location = new Point(15, 60),
                Size = new Size(575, 130),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            lblDNI = new Label { Text = "DNI:", Location = new Point(10, 30), Size = new Size(40, 23), Font = new Font("Segoe UI", 9) };
            txtDNI = new TextBox { Location = new Point(55, 27), Size = new Size(160, 23), Font = new Font("Segoe UI", 9) };
            btnBuscarSocio = new Button
            {
                Text = "🔍 Buscar",
                Location = new Point(225, 25),
                Size = new Size(90, 28),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnNuevoSocio = new Button
            {
                Text = "➕ Nuevo Socio",
                Location = new Point(325, 25),
                Size = new Size(110, 28),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            lblInfoSocio = new Label
            {
                Text = "Sin socio seleccionado",
                Location = new Point(10, 65),
                Size = new Size(550, 50),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };

            grpSocio.Controls.AddRange(new Control[] { lblDNI, txtDNI, btnBuscarSocio, btnNuevoSocio, lblInfoSocio });

            // === GRUPO LIBROS ===
            grpLibros = new GroupBox
            {
                Text = "Paso 2: Libros",
                Location = new Point(15, 200),
                Size = new Size(575, 230),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            lblISBN = new Label { Text = "ISBN:", Location = new Point(10, 30), Size = new Size(45, 23), Font = new Font("Segoe UI", 9) };
            txtISBN = new TextBox { Location = new Point(60, 27), Size = new Size(160, 23), Font = new Font("Segoe UI", 9) };
            btnAgregarLibro = new Button
            {
                Text = "📖 Agregar",
                Location = new Point(230, 25),
                Size = new Size(95, 28),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };
            btnNuevoLibro = new Button
            {
                Text = "➕ Nuevo Libro",
                Location = new Point(335, 25),
                Size = new Size(110, 28),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9)
            };

            lblInfoLibros = new Label
            {
                Text = "Libros agregados: 0",
                Location = new Point(10, 60),
                Size = new Size(550, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            lstLibros = new ListBox
            {
                Location = new Point(10, 85),
                Size = new Size(550, 130),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };

            grpLibros.Controls.AddRange(new Control[] { lblISBN, txtISBN, btnAgregarLibro, btnNuevoLibro, lblInfoLibros, lstLibros });

            // === BOTONES FINALES ===
            btnConfirmar = new Button
            {
                Text = "✅ CONFIRMAR PRÉSTAMO",
                Location = new Point(15, 445),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            btnLimpiar = new Button
            {
                Text = "🔄 Limpiar",
                Location = new Point(225, 445),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(127, 140, 141),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10)
            };

            lblEstado = new Label
            {
                Text = "",
                Location = new Point(15, 495),
                Size = new Size(575, 50),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(44, 62, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5),
                Visible = false
            };

            // Eventos
            btnBuscarSocio.Click += BtnBuscarSocio_Click;
            btnNuevoSocio.Click += BtnNuevoSocio_Click;
            btnAgregarLibro.Click += BtnAgregarLibro_Click;
            btnNuevoLibro.Click += BtnNuevoLibro_Click;
            btnConfirmar.Click += BtnConfirmar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            txtDNI.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnBuscarSocio_Click(s, e); };
            txtISBN.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnAgregarLibro_Click(s, e); };

            this.Controls.AddRange(new Control[] {
                lblTitulo, grpSocio, grpLibros, btnConfirmar, btnLimpiar, lblEstado
            });
        }

        // ===== EVENTOS =====

        private void BtnBuscarSocio_Click(object sender, EventArgs e)
        {
            try
            {
                string dni = txtDNI.Text.Trim();
                if (string.IsNullOrEmpty(dni))
                {
                    MessageBox.Show("Por favor ingresá el DNI antes de buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var socio = _controller.BuscarSocio(dni);
                if (socio == null)
                {
                    MessageBox.Show($"No se encontró ningún socio con DNI {dni}.\nPodés crear uno nuevo.", "Socio no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _socioActual = socio;
                int maxLibros = _controller.ObtenerMaximoLibros(socio.Tipo);
                lblInfoSocio.Text = $"✅ {socio.NombreCompleto} | DNI: {socio.DNI} | Email: {socio.Email} | Tipo: {socio.Tipo} | Máx. libros: {maxLibros}";
                lblInfoSocio.ForeColor = Color.FromArgb(39, 174, 96);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevoSocio_Click(object sender, EventArgs e)
        {
            var form = new FormularioNuevoSocio();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _socioActual = _controller.CrearSocio(form.DNI, form.NombreCompleto, form.Email, form.Tipo);
                    txtDNI.Text = _socioActual.DNI;
                    int maxLibros = _controller.ObtenerMaximoLibros(_socioActual.Tipo);
                    lblInfoSocio.Text = $"✅ {_socioActual.NombreCompleto} | DNI: {_socioActual.DNI} | Email: {_socioActual.Email} | Tipo: {_socioActual.Tipo} | Máx. libros: {maxLibros}";
                    lblInfoSocio.ForeColor = Color.FromArgb(39, 174, 96);
                    MessageBox.Show("Socio creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAgregarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (_socioActual == null)
                {
                    MessageBox.Show("Primero buscá o creá un socio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string isbn = txtISBN.Text.Trim();
                if (string.IsNullOrEmpty(isbn))
                {
                    MessageBox.Show("Ingresá el ISBN del libro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_isbnAgregados.Contains(isbn))
                {
                    MessageBox.Show("Ese libro ya fue agregado al préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maxLibros = _controller.ObtenerMaximoLibros(_socioActual.Tipo);
                if (_isbnAgregados.Count >= maxLibros)
                {
                    MessageBox.Show($"El socio tipo {_socioActual.Tipo} solo puede llevar hasta {maxLibros} libros.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var libro = _controller.BuscarLibro(isbn);
                if (libro == null)
                {
                    MessageBox.Show($"No se encontró libro con ISBN {isbn}.\nPodés crear uno nuevo.", "Libro no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!libro.Disponible)
                {
                    MessageBox.Show($"El libro '{libro.Titulo}' no está disponible actualmente.", "No disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _isbnAgregados.Add(isbn);
                lstLibros.Items.Add($"[{isbn}] {libro.Titulo} - {libro.Autor}");
                txtISBN.Clear();
                lblInfoLibros.Text = $"Libros agregados: {_isbnAgregados.Count} / {maxLibros}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevoLibro_Click(object sender, EventArgs e)
        {
            var form = new FormularioNuevoLibro();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var libro = _controller.CrearLibro(form.ISBN, form.Titulo, form.Autor, form.Categoria);
                    MessageBox.Show($"Libro '{libro.Titulo}' creado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtISBN.Text = libro.ISBN;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_socioActual == null)
                {
                    MessageBox.Show("Debe seleccionar un socio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_isbnAgregados.Count == 0)
                {
                    MessageBox.Show("Debe agregar al menos un libro al préstamo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var prestamo = _controller.ConfirmarPrestamo(_socioActual, new List<string>(_isbnAgregados));

                lblEstado.Visible = true;
                lblEstado.Text = $"✅ Préstamo #{prestamo.Id} confirmado | " +
                                 $"Devolución: {prestamo.FechaDevolucionEstimada:dd/MM/yyyy} | " +
                                 $"Total a pagar: ${prestamo.CostoTotal}";
                lblEstado.ForeColor = Color.FromArgb(39, 174, 96);
                lblEstado.BackColor = Color.FromArgb(212, 239, 223);

                MessageBox.Show(
                    $"¡Préstamo confirmado exitosamente!\n\n" +
                    $"ID: {prestamo.Id}\n" +
                    $"Libros: {prestamo.ISBNLibros.Count}\n" +
                    $"Total a pagar: ${prestamo.CostoTotal}\n" +
                    $"Fecha de devolución: {prestamo.FechaDevolucionEstimada:dd/MM/yyyy}",
                    "Préstamo Confirmado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al confirmar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDNI.Clear();
            txtISBN.Clear();
            _socioActual = null;
            _isbnAgregados.Clear();
            lstLibros.Items.Clear();
            lblInfoSocio.Text = "Sin socio seleccionado";
            lblInfoSocio.ForeColor = Color.Gray;
            lblInfoLibros.Text = "Libros agregados: 0";
        }
    }
}
