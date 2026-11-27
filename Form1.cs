using System;
using System.Drawing;
using System.Windows.Forms;

namespace Boletin
{
    public partial class Form1 : Form
    {
        // Controles del formulario
        TextBox txtEstudiante;
        RadioButton rdbMatutina;
        RadioButton rdbVespertina;
        ComboBox cmbAsignatura;
        TextBox txtP1;
        TextBox txtP2;
        TextBox txtP3;
        TextBox txtP4;
        CheckBox chkAsistencia;
        Button btnRegistrar;
        ListBox lstBoletin;
        Label lblPromedioGeneral;
        Label lblAprobadas;
        Label lblRecuperacion;
        Label lblReprobadas;
        Label lblSituacion;
        Button btnResumen;
        Button btnLimpiar;
        Button btnSalir;

        // Constantes
        const double NOTA_APROBADA = 70;
        const double NOTA_RECUPERACION = 60;
        const int CANTIDAD_PERIODOS = 4;

        // Variables para los contadores y el acumulador
        double sumaPromedios = 0;
        int cantidadAsignaturas = 0;
        int cantidadAprobadas = 0;
        int cantidadEnRecuperacion = 0;
        int cantidadReprobadas = 0;

        public Form1()
        {
            InitializeComponent();
            CrearFormulario();

            // Conectar los botones con sus eventos
            this.Load += Form1_Load;
            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // Crear todos los controles del formulario
        private void CrearFormulario()
        {
            this.Text = "Boletín de Calificaciones";
            this.ClientSize = new Size(860, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Grupo de datos del estudiante
            GroupBox grpDatos = new GroupBox();
            grpDatos.Text = "Datos del estudiante";
            grpDatos.Location = new Point(20, 15);
            grpDatos.Size = new Size(400, 110);
            this.Controls.Add(grpDatos);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(15, 32);
            lblNombre.AutoSize = true;
            grpDatos.Controls.Add(lblNombre);

            txtEstudiante = new TextBox();
            txtEstudiante.Location = new Point(80, 28);
            txtEstudiante.Size = new Size(300, 23);
            grpDatos.Controls.Add(txtEstudiante);

            Label lblTanda = new Label();
            lblTanda.Text = "Tanda:";
            lblTanda.Location = new Point(15, 72);
            lblTanda.AutoSize = true;
            grpDatos.Controls.Add(lblTanda);

            rdbMatutina = new RadioButton();
            rdbMatutina.Text = "Matutina";
            rdbMatutina.Location = new Point(80, 70);
            rdbMatutina.AutoSize = true;
            grpDatos.Controls.Add(rdbMatutina);

            rdbVespertina = new RadioButton();
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.Location = new Point(185, 70);
            rdbVespertina.AutoSize = true;
            grpDatos.Controls.Add(rdbVespertina);

            // Grupo de registro de asignatura
            GroupBox grpRegistro = new GroupBox();
            grpRegistro.Text = "Registro de asignatura";
            grpRegistro.Location = new Point(20, 140);
            grpRegistro.Size = new Size(400, 290);
            this.Controls.Add(grpRegistro);

            Label lblAsignatura = new Label();
            lblAsignatura.Text = "Asignatura:";
            lblAsignatura.Location = new Point(15, 32);
            lblAsignatura.AutoSize = true;
            grpRegistro.Controls.Add(lblAsignatura);

            cmbAsignatura = new ComboBox();
            cmbAsignatura.Location = new Point(105, 28);
            cmbAsignatura.Size = new Size(275, 23);
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            grpRegistro.Controls.Add(cmbAsignatura);

            Label lblCalificaciones = new Label();
            lblCalificaciones.Text = "Calificaciones por período (0 a 100):";
            lblCalificaciones.Location = new Point(15, 70);
            lblCalificaciones.AutoSize = true;
            grpRegistro.Controls.Add(lblCalificaciones);

            Label lblP1 = new Label();
            lblP1.Text = "P1";
            lblP1.Location = new Point(15, 95);
            lblP1.AutoSize = true;
            grpRegistro.Controls.Add(lblP1);

            Label lblP2 = new Label();
            lblP2.Text = "P2";
            lblP2.Location = new Point(110, 95);
            lblP2.AutoSize = true;
            grpRegistro.Controls.Add(lblP2);

            Label lblP3 = new Label();
            lblP3.Text = "P3";
            lblP3.Location = new Point(205, 95);
            lblP3.AutoSize = true;
            grpRegistro.Controls.Add(lblP3);

            Label lblP4 = new Label();
            lblP4.Text = "P4";
            lblP4.Location = new Point(300, 95);
            lblP4.AutoSize = true;
            grpRegistro.Controls.Add(lblP4);

            txtP1 = new TextBox();
            txtP1.Location = new Point(15, 118);
            txtP1.Size = new Size(85, 23);
            grpRegistro.Controls.Add(txtP1);

            txtP2 = new TextBox();
            txtP2.Location = new Point(110, 118);
            txtP2.Size = new Size(85, 23);
            grpRegistro.Controls.Add(txtP2);

            txtP3 = new TextBox();
            txtP3.Location = new Point(205, 118);
            txtP3.Size = new Size(85, 23);
            grpRegistro.Controls.Add(txtP3);

            txtP4 = new TextBox();
            txtP4.Location = new Point(300, 118);
            txtP4.Size = new Size(85, 23);
            grpRegistro.Controls.Add(txtP4);

            chkAsistencia = new CheckBox();
            chkAsistencia.Text = "Cumple la asistencia mínima (80 %)";
            chkAsistencia.Location = new Point(15, 160);
            chkAsistencia.AutoSize = true;
            grpRegistro.Controls.Add(chkAsistencia);

            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.Location = new Point(15, 200);
            btnRegistrar.Size = new Size(370, 40);
            grpRegistro.Controls.Add(btnRegistrar);

            // Grupo del boletín del estudiante
            GroupBox grpBoletin = new GroupBox();
            grpBoletin.Text = "Boletín del estudiante";
            grpBoletin.Location = new Point(440, 15);
            grpBoletin.Size = new Size(400, 240);
            this.Controls.Add(grpBoletin);

            lstBoletin = new ListBox();
            lstBoletin.Location = new Point(15, 25);
            lstBoletin.Size = new Size(370, 200);
            grpBoletin.Controls.Add(lstBoletin);

            // Grupo del resumen
            GroupBox grpResumen = new GroupBox();
            grpResumen.Text = "Resumen";
            grpResumen.Location = new Point(440, 270);
            grpResumen.Size = new Size(400, 160);
            this.Controls.Add(grpResumen);

            Label lblTextoPromedio = new Label();
            lblTextoPromedio.Text = "Promedio general:";
            lblTextoPromedio.Location = new Point(15, 30);
            lblTextoPromedio.AutoSize = true;
            grpResumen.Controls.Add(lblTextoPromedio);

            lblPromedioGeneral = new Label();
            lblPromedioGeneral.Text = "0.00";
            lblPromedioGeneral.Location = new Point(320, 30);
            lblPromedioGeneral.AutoSize = true;
            grpResumen.Controls.Add(lblPromedioGeneral);

            Label lblTextoAprobadas = new Label();
            lblTextoAprobadas.Text = "Aprobadas:";
            lblTextoAprobadas.Location = new Point(15, 55);
            lblTextoAprobadas.AutoSize = true;
            grpResumen.Controls.Add(lblTextoAprobadas);

            lblAprobadas = new Label();
            lblAprobadas.Text = "0";
            lblAprobadas.Location = new Point(320, 55);
            lblAprobadas.AutoSize = true;
            grpResumen.Controls.Add(lblAprobadas);

            Label lblTextoRecuperacion = new Label();
            lblTextoRecuperacion.Text = "En recuperación:";
            lblTextoRecuperacion.Location = new Point(15, 80);
            lblTextoRecuperacion.AutoSize = true;
            grpResumen.Controls.Add(lblTextoRecuperacion);

            lblRecuperacion = new Label();
            lblRecuperacion.Text = "0";
            lblRecuperacion.Location = new Point(320, 80);
            lblRecuperacion.AutoSize = true;
            grpResumen.Controls.Add(lblRecuperacion);

            Label lblTextoReprobadas = new Label();
            lblTextoReprobadas.Text = "Reprobadas:";
            lblTextoReprobadas.Location = new Point(15, 105);
            lblTextoReprobadas.AutoSize = true;
            grpResumen.Controls.Add(lblTextoReprobadas);

            lblReprobadas = new Label();
            lblReprobadas.Text = "0";
            lblReprobadas.Location = new Point(320, 105);
            lblReprobadas.AutoSize = true;
            grpResumen.Controls.Add(lblReprobadas);

            Label lblTextoSituacion = new Label();
            lblTextoSituacion.Text = "Situación:";
            lblTextoSituacion.Location = new Point(15, 132);
            lblTextoSituacion.AutoSize = true;
            grpResumen.Controls.Add(lblTextoSituacion);

            lblSituacion = new Label();
            lblSituacion.Text = "";
            lblSituacion.Location = new Point(85, 132);
            lblSituacion.AutoSize = true;
            grpResumen.Controls.Add(lblSituacion);

            // Botones de abajo
            btnResumen = new Button();
            btnResumen.Text = "Mostrar resumen";
            btnResumen.Location = new Point(20, 450);
            btnResumen.Size = new Size(260, 40);
            this.Controls.Add(btnResumen);

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(300, 450);
            btnLimpiar.Size = new Size(260, 40);
            this.Controls.Add(btnLimpiar);

            btnSalir = new Button();
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(580, 450);
            btnSalir.Size = new Size(260, 40);
            this.Controls.Add(btnSalir);
        }

        // Cuando el formulario abre, se cargan las asignaturas
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");
        }

        // Botón Registrar asignatura
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Revisar que el nombre no esté vacío
            if (txtEstudiante.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre del estudiante.");
                return;
            }

            // Revisar que se eligió una tanda
            if (rdbMatutina.Checked == false && rdbVespertina.Checked == false)
            {
                MessageBox.Show("Selecciona la tanda del estudiante.");
                return;
            }

            // Revisar que se eligió una asignatura
            if (cmbAsignatura.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una asignatura.");
                return;
            }

            // Revisar que las calificaciones sean números de 0 a 100
            double p1;
            double p2;
            double p3;
            double p4;

            if (double.TryParse(txtP1.Text, out p1) == false || p1 < 0 || p1 > 100)
            {
                MessageBox.Show("La calificación P1 debe ser un número de 0 a 100.");
                return;
            }

            if (double.TryParse(txtP2.Text, out p2) == false || p2 < 0 || p2 > 100)
            {
                MessageBox.Show("La calificación P2 debe ser un número de 0 a 100.");
                return;
            }

            if (double.TryParse(txtP3.Text, out p3) == false || p3 < 0 || p3 > 100)
            {
                MessageBox.Show("La calificación P3 debe ser un número de 0 a 100.");
                return;
            }

            if (double.TryParse(txtP4.Text, out p4) == false || p4 < 0 || p4 > 100)
            {
                MessageBox.Show("La calificación P4 debe ser un número de 0 a 100.");
                return;
            }

            // Calcular el promedio de la asignatura
            double promedio = (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;

            // Buscar la situación de la asignatura
            string situacion;

            if (chkAsistencia.Checked == false)
            {
                situacion = "Reprobada por asistencia";
                cantidadReprobadas = cantidadReprobadas + 1;
            }
            else if (promedio >= NOTA_APROBADA)
            {
                situacion = "Aprobada";
                cantidadAprobadas = cantidadAprobadas + 1;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacion = "En recuperación";
                cantidadEnRecuperacion = cantidadEnRecuperacion + 1;
            }
            else
            {
                situacion = "Reprobada";
                cantidadReprobadas = cantidadReprobadas + 1;
            }

            // Agregar la asignatura a la lista
            lstBoletin.Items.Add(cmbAsignatura.Text + " - " + promedio.ToString("0.00") + " - " + situacion);

            // Sumar el promedio y contar la asignatura
            sumaPromedios = sumaPromedios + promedio;
            cantidadAsignaturas = cantidadAsignaturas + 1;

            // Limpiar las casillas de la asignatura
            cmbAsignatura.SelectedIndex = -1;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = false;
        }

        // Botón Mostrar resumen
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Revisar que haya asignaturas registradas
            if (cantidadAsignaturas == 0)
            {
                MessageBox.Show("Primero registra al menos una asignatura.");
                return;
            }

            // Calcular el promedio general
            double promedioGeneral = sumaPromedios / cantidadAsignaturas;

            // Mostrar el resumen
            lblPromedioGeneral.Text = promedioGeneral.ToString("0.00");
            lblAprobadas.Text = cantidadAprobadas.ToString();
            lblRecuperacion.Text = cantidadEnRecuperacion.ToString();
            lblReprobadas.Text = cantidadReprobadas.ToString();

            // Buscar la situación general
            if (cantidadReprobadas > 0)
            {
                lblSituacion.Text = "Tiene asignaturas reprobadas";
            }
            else if (cantidadEnRecuperacion > 0)
            {
                lblSituacion.Text = "Tiene asignaturas en recuperación";
            }
            else
            {
                lblSituacion.Text = "Aprobó todas las asignaturas";
            }
        }

        // Botón Limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            cmbAsignatura.SelectedIndex = -1;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = false;

            lstBoletin.Items.Clear();
            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "";

            sumaPromedios = 0;
            cantidadAsignaturas = 0;
            cantidadAprobadas = 0;
            cantidadEnRecuperacion = 0;
            cantidadReprobadas = 0;
        }

        // Botón Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}