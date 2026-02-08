using dominio;
using negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.IO;
using presentacion;

namespace presentacion
{
    public partial class frmAltaArticulo : Form
    {
        private Articulo articulo = null;
        private OpenFileDialog archivo = null;

        public Button botonAceptar => btnAceptar;
        public Button botonCancelar => btnCancelar;
        public Button botonAgregarImagen => btnAgregatImagen;

        public frmAltaArticulo()
        {
            InitializeComponent();
        }
        public frmAltaArticulo(Articulo articulo)
        {
            InitializeComponent();
            this.articulo = articulo;
            Text = "Modificar Articulo";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                string imagenRutaDestino;

                if(articulo ==  null)
                    articulo = new Articulo();

                articulo.Codigo = txtCodigo.Text;
                articulo.Nombre = txtNombre.Text;
                articulo.Descripcion = txtDescripcion.Text;
                articulo.MarcaTipo = (Marca)cboMarca.SelectedItem;
                articulo.CategoriaTipo = (Categoria)cboCategoria.SelectedItem;
                articulo.ImagenUrl = txtImagenUrl.Text;
                articulo.Precio = decimal.Parse(txtPrecio.Text);

                if (archivo != null)
                {
                    imagenRutaDestino = Path.Combine(ConfigurationManager.AppSettings["images-folder"] + archivo.SafeFileName);
                    // Guardar imagen
                    if (!File.Exists(imagenRutaDestino))
                    {
                        if (articulo != null && !(txtImagenUrl.Text.ToLower().Contains("http")))
                            File.Copy(archivo.FileName, ConfigurationManager.AppSettings["images-folder"] + archivo.SafeFileName);
                    }
                    else
                        MessageBox.Show("La imagen ya se encuentra cargada." + Environment.NewLine + "Es posible que comparta la imagen con otro articulo." + Environment.NewLine + "Puede dejarla, o volver a modificar la imagen.");
                    articulo.ImagenUrl = imagenRutaDestino;
                }

                if (articulo.Id != 0)
                {
                    if (articulo != null)
                        {
                        negocio.modificar(articulo);
                        MessageBox.Show("Modificado exitosamente.");
                    }                         
                }
                else
                {
                    negocio.agregar(articulo);
                    MessageBox.Show("Agregado exitosamente.");
                }

                Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void frmAltaArticulo_Load(object sender, EventArgs e)
        {
            MarcaNegocio marcaNegocio = new MarcaNegocio();
            CategoriaNegocio categoriaNegocio = new CategoriaNegocio();

            try
            {
                cboMarca.DataSource = marcaNegocio.listar();
                cboMarca.ValueMember = "Id";
                cboMarca.DisplayMember = "Descripcion";

                cboCategoria.DataSource = categoriaNegocio.listar();
                cboCategoria.ValueMember = "Id";
                cboCategoria.DisplayMember = "Descripcion";

                if(articulo != null)
                {
                    txtCodigo.Text = articulo.Codigo;
                    txtNombre.Text = articulo.Nombre;
                    txtDescripcion.Text = articulo.Descripcion;
                    txtImagenUrl.Text = articulo.ImagenUrl;
                    cboMarca.SelectedValue = articulo.MarcaTipo.Id;
                    cboCategoria.SelectedValue = articulo.CategoriaTipo.Id;
                    cargarImagen(articulo.ImagenUrl);
                    txtPrecio.Text = articulo.Precio.ToString();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void txtImagenUrl_Leave(object sender, EventArgs e)
        {
            cargarImagen(txtImagenUrl.Text);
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

        private void btnAgregatImagen_Click(object sender, EventArgs e)
        {
            archivo = new OpenFileDialog();
            archivo.Filter = "png|*.png| jpg|*.jpg";

            if(archivo.ShowDialog() == DialogResult.OK)
            {
                txtImagenUrl.Text = archivo.FileName;
                cargarImagen(archivo.FileName);
             }
        }

        private void guardarImagen(string rutaOrigen, string carpetaDestino)
        {
            string carpeta = ConfigurationManager.AppSettings[carpetaDestino];

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            if (articulo != null && !(txtImagenUrl.Text.ToLower().Contains("http")))
                File.Copy(rutaOrigen, carpetaDestino + archivo.SafeFileName);
        }
    }
}
