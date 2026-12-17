using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bd007_CasasRurales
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

        public System.Data.DataSet leerServiciosCasa(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format("Select * from servicios where IdCtr={0}", this.IdCtr);
            return oBaseDatos.operacionesSelect(cadenaSQL);
        }

        public void valorarPropiedades(System.Data.DataSet ds)
        {
            this.IdCtr = Convert.ToInt32(ds.Tables[0].Rows[fila][0]);

            for(int i = 0; i < _servicios.GetLength(0); i++)
            {
                this.Servicios[1] = ds.Tables[0].Rows[0][i + 1].ToString(); // i + 1 porque empieza en 0
            }
        }

    }
}
