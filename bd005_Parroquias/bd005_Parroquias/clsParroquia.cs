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
        public void buscarTexto(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format("SELECT * FROM Parroquias INNER JOIN Concellos ON Parroquias.IdConcello = Concellos.IdConcello");

            oBaseDatos.operacionesSelect(cadenaSQL);
        }
    }
}
