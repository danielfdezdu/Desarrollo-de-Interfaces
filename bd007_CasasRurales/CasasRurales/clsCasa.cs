using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bd007_CasasRurales
{
    class clsCasa
    {
        #region "propiedades"
        private int _idCtr;
        private string _nome;
        private string _titular;
        private string _localidade;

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
        public string Nome
        {
            get
            {
                return _nome;
            }

            set
            {
                _nome = value;
            }
        }
        public string Titular
        {
            get
            {
                return _titular;
            }

            set
            {
                _titular = value;
            }
        }
        public string Localidade
        {
            get
            {
                return _localidade;
            }

            set
            {
                _localidade = value;
            }
        }
        #endregion

        public System.Data.DataSet leerCasas(clsBD oBaseDatos)
        {
            string cadenaSQL = "Select * from CasasTR";
            return oBaseDatos.operacionesSelect(cadenaSQL);
        }

        public void valorarPropiedades(System.Data.DataSet ds, int fila)
        {
            this.IdCtr = Convert.ToInt32(ds.Tables[0].Rows[fila][0]);
            this.Nome = ds.Tables[0].Rows[fila][1].ToString();
            this.Titular = ds.Tables[0].Rows[fila][2].ToString();
            this.Localidade = ds.Tables[0].Rows[fila][3].ToString();
        }

    }
}
