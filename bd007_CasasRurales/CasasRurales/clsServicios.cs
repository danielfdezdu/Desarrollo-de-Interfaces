using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasasRurales
{
    class clsServicios
    {
        #region "propiedades"
        private int _idCtr;
        private string[] _servicios = new string[7];

        public int IdCtr
        {
            get
            {
                return _idCtr;
            }

            set
            {
                _idCtr = value;
            }
        }
        public string[] Servicios
        {
            get
            {
                return _servicios;
            }

            set
            {
                _servicios = value;
            }
        }
        #endregion

  
    }
}
