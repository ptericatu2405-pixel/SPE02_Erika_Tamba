/* registro académico mediante TabControl en C#
 Nombres: Erika Tamba
 grupo:practico del grupo 3

 descripcion:
Se desarrolló una aplicación en C# utilizando Windows Forms y el componente TabControl, 
que permite organizar un formulario de registro académico mediante diferentes pestañas. 
El programa contempla el ingreso de datos personales, la selección de materias y la solicitud 
opcional de una beca. Además, incorpora validaciones para evitar que el usuario avance sin 
completar la información requerida y una sección de resumen para verificar los datos antes de 
confirmar el registro.

2. Resultados
Se implementó un formulario organizado mediante pestañas para facilitar el ingreso de información.
Se incorporaron campos para registrar el nombre completo y el correo electrónico del estudiante.
Se programaron validaciones para comprobar que los campos obligatorios estén completos.
Se añadió una pestaña dinámica que permite ingresar el motivo de solicitud de una beca.
Se implementó una sección de resumen que muestra la información registrada antes de finalizar el proceso.

*/
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DemoTabControl
{
    public partial class TabControl : Form
    {
        private TabPage tpBeca;
        private TextBox txtMotivoBeca;

        public TabControl()
        {
            InitializeComponent();
        }

        private void frmDemoTabControl_Load(object sender, EventArgs e)
        {
            cmbMateria.Items.Add("Programación Visual");
            cmbMateria.Items.Add("Base de Datos");
            cmbMateria.Items.Add("Ingeniería de Software");
            cmbMateria.Items.Add("Redes de Computadores");
        }

        private void btnSiguiente1_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 1;
        }

        private void btnAnterior2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 0;
        }

        private void btnSiguiente2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 2;
        }

        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = tabAsistente.SelectedIndex - 1;
        }

        private void tabAsistente_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex > 0 &&
                (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCorreo.Text)))
            {
                MessageBox.Show("Complete su nombre y correo antes de avanzar.");
                e.Cancel = true;
                return;
            }

            if (e.TabPageIndex > tabAsistente.TabPages.IndexOf(tpCurso) && cmbMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una materia antes de continuar.");
                e.Cancel = true;
            }
        }

        private void chkBeca_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBeca.Checked)
            {
                tpBeca = new TabPage();
                tpBeca.Name = "tpBeca";
                tpBeca.Text = "Beca";
                tpBeca.UseVisualStyleBackColor = true;

                Label lblMotivoBeca = new Label();
                lblMotivoBeca.AutoSize = true;
                lblMotivoBeca.Location = new Point(24, 24);
                lblMotivoBeca.Text = "Motivo de solicitud:";

                txtMotivoBeca = new TextBox();
                txtMotivoBeca.Name = "txtMotivoBeca";
                txtMotivoBeca.Multiline = true;
                txtMotivoBeca.Location = new Point(24, 50);
                txtMotivoBeca.Size = new Size(430, 150);

                tpBeca.Controls.Add(lblMotivoBeca);
                tpBeca.Controls.Add(txtMotivoBeca);

                tabAsistente.TabPages.Insert(2, tpBeca);
            }
            else
            {
                tabAsistente.TabPages.Remove(tpBeca);
            }
        }

        private void tabAsistente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAsistente.SelectedTab == tpResumen)
            {
                string nombre = txtNombre.Text.Trim();
                string correo = txtCorreo.Text.Trim();

                string materia;
                if (cmbMateria.SelectedItem != null)
                {
                    materia = cmbMateria.SelectedItem.ToString();
                }
                else
                {
                    materia = "No seleccionada";
                }

                string beca;
                if (chkBeca.Checked)
                {
                    beca = "Sí";
                }
                else
                {
                    beca = "No";
                }

                string resumen = "Resumen de datos:\r\n\r\n" +
                                 "Nombre completo: " + nombre + "\r\n" +
                                 "Correo electrónico: " + correo + "\r\n" +
                                 "Materia elegida: " + materia + "\r\n" +
                                 "Solicitó beca: " + beca;

                if (chkBeca.Checked && txtMotivoBeca != null && !string.IsNullOrWhiteSpace(txtMotivoBeca.Text))
                {
                    resumen = resumen + "\r\nMotivo de beca: " + txtMotivoBeca.Text.Trim();
                }

                lblResumen.Text = resumen;
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Registro completado correctamente.");
        }
    }
}
/*  
 *  3. Recomendaciones
Verificar que los nombres de los controles coincidan entre el código y el diseñador para evitar errores de compilación.
Comprobar el funcionamiento de los botones de navegación entre las diferentes pestañas.
Realizar pruebas con campos vacíos para verificar que las validaciones funcionen correctamente.
Mejorar la validación del correo electrónico para evitar el ingreso de direcciones incorrectas.
Mantener el código organizado y utilizar nombres descriptivos para facilitar futuras modificaciones.*/