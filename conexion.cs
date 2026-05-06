using System;
using System.Data.SqlClient;

namespace GestionParticipantes_3196323
{
    class conexion
    {
        // Parámetros para la cadena conexión
        public string servidor, usuario, clave, db;
        public string cadena;

        // función que tendrá la cadena de conexión
        public void conec()
        {
            servidor = @"CASTWINGS\SQLEXPRESS";
            db       = "DB_GestionParticipantes_3196323";
            usuario  = "sa";
            clave    = "123";
            cadena   = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
