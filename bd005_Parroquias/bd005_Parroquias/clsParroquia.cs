using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bd005_Parroquias
{
    class clsParroquia
    {
        // Propiedades
        private string _texto;

        public string Texto
        {
            get {return _texto;}
            set { _texto = value;}
        }

        // metódo que busque el <<Texto>> dentro del nombre Parroquia o del nombre Concello
        public System.Data.DataSet buscarTexto(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format(@"SELECT Parroquias.Parroquia, Parroquias.Advocacion, Concellos.Concello
                                        FROM Parroquias INNER JOIN Concellos ON Parroquias.IdConcello = Concellos.IdConcello
                                        WHERE Parroquias.Parroquia like '%{0}%'
                                        OR Concellos.Concello like '%{0}%'", this.Texto);

            return oBaseDatos.operacionesSelect(cadenaSQL);
        }
    }
}
