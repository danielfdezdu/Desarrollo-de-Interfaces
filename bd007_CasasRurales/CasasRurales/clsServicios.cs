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
            for(int i = 1; i < ds.Tables[0].Columns.Count; i++)
            {
                this.Servicios[i-1] = ds.Tables[0].Rows[0][i].ToString(); // i + 1 porque empieza en 0
            }
        }

        public void modificarServicios(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format(@"update servicios set Restaurante = '{0}', Cafeteria = '{1}', 
                                                             Television = '{2}', Aparcadoiro = '{3}', Minusvalidos = '{4}', Aire = '{5}', Medico = '{6}' where idCtr = {7}",
                                                             this.Servicios[0], this.Servicios[1], this.Servicios[2], this.Servicios[3],
                                                             this.Servicios[4], this.Servicios[5], this.Servicios[6], this.IdCtr);
            oBaseDatos.operacionesNonSelect(cadenaSQL, "update");
        }
    }
}
