using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using capa_datos;
using trabajo_practico_banco.CapaEntidad;

namespace capanegocio
{
    public class CN_Usuario
    {
        CD_Usuario datos = new CD_Usuario();

        public bool RegistrarUsuario(Usuario usuario)
        {
            if (usuario == null ||
                string.IsNullOrWhiteSpace(usuario.Nombre) ||
                string.IsNullOrWhiteSpace(usuario.Clave))
            {
                throw new Exception(
                    "Complete todos los campos.");
            }

            return datos.RegistrarUsuario(
                usuario.Nombre,
                usuario.Clave);
        }
    }
  
}

