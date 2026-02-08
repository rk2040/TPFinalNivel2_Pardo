using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TPFinalNivel2_Pardo.Helper
{
    public static class Helper
    {

        public static bool esNumero(string cadena)
        {
            foreach (char caracter in cadena)
            {
                if (!(char.IsNumber(caracter)))
                    return false;
            }
            return true;
        }



        public static void eliminarImagen(string rutaImagen)
        {
            if (string.IsNullOrEmpty(rutaImagen))
                return;

            if (File.Exists(rutaImagen))
                File.Delete(rutaImagen);
        }
    }
}
