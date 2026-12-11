using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bd06_Concesionario
{
    class clsCoche
    {
        //******clsCoche
        //      propiedades: idMarca(int) , idModelo(string)
        //      métodos:
        //          -leerMarcas(clsbd)-> dataset
        //          -leerModelos(clsbd)-> dataset
        //          -leerCoches(clsbd)-> dataset

        private int _idMarca;
        private string _idModelo;

        public int IdMarca
        {
            get
            {
                return _idMarca;
            }

            set
            {
                _idMarca = value;
            }
        }

        public string IdModelo
        {
            get
            {
                return _idModelo;
            }

            set
            {
                _idModelo = value;
            }
        }

        public System.Data.DataSet leerMarcas(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = "SELECT * FROM Marca";
            return oBaseDatos.operacionesSelect(cadenaSQL);
        }

        public System.Data.DataSet leerModelos(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format("SELECT * FROM Modelo WHERE idMarca={0}", this.IdMarca);
            return oBaseDatos.operacionesSelect(cadenaSQL);
        }

        public System.Data.DataSet leerCoches(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format("SELECT * FROM Coche WHERE idModelo='{0}'", this.IdModelo);
            return oBaseDatos.operacionesSelect(cadenaSQL);
        }

    }
}
