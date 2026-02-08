using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using dominio;
using negocio;
using TPFinalNivel2_Pardo;
using TPFinalNivel2_Pardo.Helper; // -------

namespace presentacion
{
    public partial class frmArticulos : Form
    {
        // Creo la lista donde se va a trabajar
        private List<Articulo> listaArticulos;

        public frmArticulos()
        {
            InitializeComponent();
        }

        private void frmArticulos_Load(object sender, EventArgs e)
        {
            cargar();

            cboCampo.Items.Add("Codigo");
            cboCampo.Items.Add("Nombre");
            cboCampo.Items.Add("Descripcion");
            cboCampo.Items.Add("Marca");
            cboCampo.Items.Add("Categoria");
            cboCampo.Items.Add("Precio");

            tsbAgregar.Click += btnAgregar_Click;
            tsmArchivoAgregar.Click += btnAgregar_Click;
            tsmOpcionesAgregar.Click += btnAgregar_Click;

            tsbModificar.Click += btnModificar_Click;
            tsmOpcionesModificar.Click += btnModificar_Click;

            tsbEliminar.Click += btnEliminarFisico_Click;
            tsmOpcionesEliminar.Click += btnEliminarFisico_Click;
            //btnSalir.Click += btnSalir_Click;
            tsbSalir.Click += btnSalir_Click;
            tsmArchivoSalir.Click += btnSalir_Click;
        }


        private void cargar()
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            
            try
            {
                listaArticulos = negocio.listar();
                dgvArticulos.DataSource = listaArticulos;
                cargarImagen(listaArticulos[0].ImagenUrl);
                ocultarColumnas();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void ocultarColumnas()
        {
            dgvArticulos.Columns["Id"].Visible = false;
            dgvArticulos.Columns["ImagenUrl"].Visible = false;
        }

        private void cargarImagen(string imagen)
        {
            try
            {
                pbxArticulo.Load(imagen);
            }
            catch (Exception ex)
            {
                pbxArticulo.Load("https://i.pinimg.com/originals/7c/b0/58/7cb058fa0c043da7fada14f01073297c.jpg");
            }
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvArticulos.CurrentRow != null)
            {
                Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                cargarImagen(seleccionado.ImagenUrl);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAltaArticulo alta = new frmAltaArticulo();
            alta.ShowDialog();
            cargar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                Articulo seleccionado = new Articulo();
                if (dgvArticulos.CurrentRow != null)
                {
                    seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                    frmAltaArticulo modificar = new frmAltaArticulo(seleccionado);
                    modificar.ShowDialog();
                }
                else MessageBox.Show("Seleccione un articulo por favor.");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }

            cargar();
        }

        private void btnEliminarFisico_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            Articulo seleccionado;

            try
            {
                DialogResult respuesta = MessageBox.Show("Quiere eliminar el articulo selecionado?", "Eliminado.", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if(respuesta == DialogResult.Yes)
                {
                    if (dgvArticulos.CurrentRow != null)
                    {
                        seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                        negocio.eliminar(seleccionado.Id);
                        cargar();
                    }
                    else MessageBox.Show("Seleccione un articulo por favor.");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void txtFiltroRapido_TextChanged(object sender, EventArgs e)
        {
            List<Articulo> listaFiltrada;
            string filtro = txtFiltroRapido.Text;

            if (filtro != "")
                listaFiltrada = listaArticulos.FindAll(x => x.Codigo.ToLower().Contains(filtro.ToLower()) || x.Nombre.ToLower().Contains(filtro.ToLower()) || x.Descripcion.ToLower().Contains(filtro.ToLower()) || x.MarcaTipo.Descripcion.ToLower().Contains(filtro.ToLower()) || x.CategoriaTipo.Descripcion.ToLower().Contains(filtro.ToLower()));
            else
                listaFiltrada = listaArticulos;

            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = listaFiltrada;
            ocultarColumnas();
        }

        private void cboCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCampo.SelectedIndex != -1)
            {
            string opcion = cboCampo.SelectedItem.ToString();

                if (opcion == "Precio")
                {
                    cboCriterio.Items.Clear();
                    cboCriterio.Items.Add("Mayor a");
                    cboCriterio.Items.Add("Menor a");
                    cboCriterio.Items.Add("Exacto");
                }
                else
                {
                    cboCriterio.Items.Clear();
                    cboCriterio.Items.Add("Empieza con");
                    cboCriterio.Items.Add("Termina con");
                    cboCriterio.Items.Add("Contiene");
                }
            }
        }

        private bool validarFiltro()
        {
            if(cboCampo.SelectedIndex == -1)
            {
                lblCampoVacio.Visible = true;
                return true;
            }
            else lblCampoVacio.Visible = false;

            if (cboCriterio.SelectedIndex == -1)
            {
                lblCriterioVacio.Visible = true;
                return true;
            }
            else lblCriterioVacio.Visible = false;

            if(cboCampo.SelectedItem.ToString() == "Precio")
            {
                if (string.IsNullOrEmpty(txtFiltroAvanzado.Text))
                {
                    lblNumeroVacio.Visible = true;
                    return true;
                }
                else lblNumeroVacio.Visible = false;

                if (!(Helper.esNumero(txtFiltroAvanzado.Text)))
                {
                    lblNumeroYLetra.Visible = true;
                    return true;
                }
                else lblNumeroYLetra.Visible = false;
            }

            return false;
        }
        
        private void btnFiltroAvanzado_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                if (validarFiltro())
                    return;

                string campo = cboCampo.SelectedItem.ToString();
                string criterio = cboCriterio.SelectedItem.ToString();
                string filtro = txtFiltroAvanzado.Text;

                dgvArticulos.DataSource = negocio.filtrar(campo, criterio, filtro);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCancelarFiltro_Click(object sender, EventArgs e)
        {
            cboCampo.SelectedIndex = -1;
            cboCriterio.SelectedIndex = -1;
            lblCampoVacio.Visible = false;
            lblCriterioVacio.Visible = false;
            lblNumeroVacio.Visible = false;
            lblNumeroYLetra.Visible = false;
            txtFiltroAvanzado.Text = "";
        }

        //Habilita o edshabilita botones que interactuan con DataGrid
        private void dgvArticulos_DataSourceChanged(object sender, EventArgs e)
        {
            btnEliminarFisico.Enabled = dgvArticulos.RowCount > 0;
            btnModificar.Enabled = dgvArticulos.RowCount > 0;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("Quiere salir de la Aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
                Close();
        }

        private void acercaDeLaAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("TPFinalN2_Pardo" + Environment.NewLine + "C# Nivel 2." + Environment.NewLine + "Docente: Maximiliano Sar Fernández");
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            try
            {
                Articulo seleccionado = new Articulo();
                if (dgvArticulos.CurrentRow != null)
                {
                    seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                    frmAltaArticulo modificar = new frmAltaArticulo(seleccionado);
                    modificar.Text = "Detalles del Articulo";
                    modificar.botonAceptar.Visible = false;
                    modificar.botonCancelar.Visible = false;
                    modificar.botonAgregarImagen.Visible = false;
                    modificar.ShowDialog();
                }
                else MessageBox.Show("Seleccione un articulo por favor.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            cargar();
        }

        private void dgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDetalle_Click(sender, e);
        }
    }
}