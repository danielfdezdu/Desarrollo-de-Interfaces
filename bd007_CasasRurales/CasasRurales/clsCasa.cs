using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasasRurales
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

        public System.Data.DataSet leerCasas(clsCasa)
        {

        }

    }
}
