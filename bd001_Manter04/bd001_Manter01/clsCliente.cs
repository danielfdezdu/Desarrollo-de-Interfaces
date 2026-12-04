using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bd001_Manter01
{
    class clsCliente
    {
        #region "propiedades"
        private int _id;
        private string _apelido1;
        private string _apelido2;
        private string _nome;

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

        public int Id
        {
            get
            {
                return _id;
            }

            set
            {
                _id = value;
            }
        }

        public string Apelido1
        {
            get
            {
                return _apelido1;
            }

            set
            {
                _apelido1 = value;
            }
        }

        public string Apelido2
        {
            get
            {
                return _apelido2;
            }

            set
            {
                _apelido2 = value;
            }
        }
        #endregion

        public void engadirCliente(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format(@"insert into Clientes (Apelido1, Apelido2, Nome)
                                            values ('{0}','{1}','{2}')",
                                        this.Apelido1,
                                        this.Apelido2,
                                        this.Nome,
                                        this.Id);

            oBaseDatos.operacionesNonSelect(cadenaSQL, "INSERTAR");
        }

        public void borrarCliente(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format("Delete from Clientes where id={0}", this.Id);

            oBaseDatos.operacionesNonSelect(cadenaSQL, "ELIMINAR");
        }

        public void modificarCliente(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = string.Format(@"update Clientes set Apelido1='{0}', Apelido2='{1}', Nome='{2}'
                                            where id={3}",
                                        this.Apelido1,
                                        this.Apelido2,
                                        this.Nome,
                                        this.Id);

            oBaseDatos.operacionesNonSelect(cadenaSQL, "UPDATE");
        }

        public System.Data.DataSet leerTodosLosClientes(clsBD oBaseDatos)
        {
            string cadenaSQL;
            cadenaSQL = "Select * from Clientes order by Apelido1, Apelido2";

            return oBaseDatos.operacionesSelect(cadenaSQL);
        }
    }
}