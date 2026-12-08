using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data; //Esta libreria es para usar bases de datos
using System.Data.SqlClient; //Esta libreria permite usar SQLServer

namespace miPrimeaAplicacion {
    internal class Conexion {
        //Definir los miembros, atributos y metodos de la clase
        public SqlConnection objConexion = new SqlConnection(); //Conectarme a la BD
        public SqlCommand objComando = new SqlCommand(); //Ejecutar consultas (Insert, update, delete, select) SQL en la BD
        public SqlDataAdapter objDataAdapter = new SqlDataAdapter();//un puente entre la BD y la aplicacion.
        DataSet objDs = new DataSet(); //Representa una copia en memoria de la arquitectura de la BD

        public Conexion() {//Constructor e inicializador de los miembros de la clase
            String cadenaCoenxion = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=db_academica;Integrated Security=True";
            objConexion.ConnectionString = cadenaCoenxion;
            using (var inicial = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True"))
            {
                inicial.Open();
                using (var cmd = new SqlCommand("IF DB_ID(N'db_academica') IS NULL CREATE DATABASE db_academica", inicial))
                    cmd.ExecuteNonQuery();
            }
            objConexion.Open();
            using (var cmd = new SqlCommand("IF OBJECT_ID('dbo.alumnos','U') IS NULL CREATE TABLE dbo.alumnos(idAlumno INT IDENTITY PRIMARY KEY,codigo VARCHAR(25),nombre VARCHAR(100),direccion VARCHAR(120),telefono VARCHAR(20),email VARCHAR(120)); IF OBJECT_ID('dbo.materias','U') IS NULL CREATE TABLE dbo.materias(idMateria INT IDENTITY PRIMARY KEY,codigo INT,nombre VARCHAR(100),uv INT);", objConexion))
                cmd.ExecuteNonQuery();
            crearTablaUsuarios(); //Crea la tabla usuarios_USTR081726 y sus 3 registros si aun no existen
        }
        // Punto 1: crea la tabla usuarios_USTR081726 (cambie USTR081726 por su codigo) con 3 registros
        private void crearTablaUsuarios()
        {
            String sql =
                "IF OBJECT_ID('usuarios_USTR081726','U') IS NULL " +
                "CREATE TABLE usuarios_USTR081726 (" +
                "idUsuario INT IDENTITY(1,1) PRIMARY KEY, " +
                "usuario VARCHAR(35), clave VARCHAR(35), nombre VARCHAR(65), " +
                "direccion VARCHAR(85), telefono VARCHAR(9));";
            ejecutarSQL(sql);
        }
        public DataSet obtenerDatos() {
            objDs.Clear();//Limpiar el datase.
            objComando.Connection = objConexion;//Establcer la conexion para ejecutar consultas a la BD

            objDataAdapter.SelectCommand = objComando;
            objComando.CommandText = "SELECT * FROM alumnos";
            objDataAdapter.Fill(objDs, "alumnos"); //tomamos los datos de la BD y llenamos el ds

            //Punto 3: DataSet (tabla en memoria) para la tabla usuarios
            objComando.CommandText = "SELECT idUsuario, usuario, clave, nombre, direccion, telefono FROM usuarios_USTR081726";
            objDataAdapter.Fill(objDs, "usuarios_USTR081726");

            return objDs;
        }
        public string administrarDatosAlumnos(String[] datos, String accion)
        {
            String sql = "";
            if (accion == "nuevo"){
                sql = "INSERT INTO alumnos(codigo,nombre,direccion,telefono,email) VALUES ('" + datos[1] + "', '" + datos[2] + "', '" + datos[3] + "', '" + datos[4] + "', '" + datos[5] + "')";
            }else if (accion == "modificar"){
                sql = "UPDATE alumnos SET codigo='" + datos[1] + "', nombre='" + datos[2] + "', direccion='" + datos[3] + "', telefono='" + datos[4] + "', email='" + datos[5] + "' WHERE idAlumno='" + datos[0] + "'";
            }else if (accion == "eliminar"){
                sql = "DELETE FROM alumnos WHERE idAlumno='" + datos[0] + "'";
            }
            return ejecutarSQL(sql);
        }
        public string administrarDatosMaterias(String[] datos, String accion){
            String sql = "";
            if (accion == "nuevo"){
                sql = "INSERT INTO materias(codigo,nombre,uv) VALUES ('" + datos[1] + "', '" + datos[2] + "', '" + datos[3] + "')";
            }else if (accion == "modificar"){
                sql = "UPDATE materias SET codigo='" + datos[1] + "', nombre='" + datos[2] + "', uv='" + datos[3] + "' WHERE idMateria='" + datos[0] + "'";
            }else if (accion == "eliminar"){
                sql = "DELETE FROM materias WHERE idMateria='" + datos[0] + "'";
            }
            return ejecutarSQL(sql);
        }
        //Punto 4: mantenimiento de la tabla usuarios, llama al metodo que ejecuta el SQL (ejecutarSQL)
        public string mantenimiento_usuarios_USTR081726(String[] datos, String accion)
        {
            //Evitar que una comilla simple rompa la sentencia SQL
            for (int i = 0; i < datos.Length; i++)
                datos[i] = datos[i].Replace("'", "''");

            String sql = "";
            if (accion == "nuevo"){
                sql = "INSERT INTO usuarios_USTR081726(usuario,clave,nombre,direccion,telefono) VALUES ('" + datos[1] + "', '" + datos[2] + "', '" + datos[3] + "', '" + datos[4] + "', '" + datos[5] + "')";
            }else if (accion == "modificar"){
                sql = "UPDATE usuarios_USTR081726 SET usuario='" + datos[1] + "', clave='" + datos[2] + "', nombre='" + datos[3] + "', direccion='" + datos[4] + "', telefono='" + datos[5] + "' WHERE idUsuario='" + datos[0] + "'";
            }else if (accion == "eliminar"){
                sql = "DELETE FROM usuarios_USTR081726 WHERE idUsuario='" + datos[0] + "'";
            }
            return ejecutarSQL(sql);
        }
        public String ejecutarSQL(String sql)
        {
            try
            {
                objComando.Connection = objConexion;
                objComando.CommandText = sql;
                return objComando.ExecuteNonQuery().ToString();
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

    }
}
