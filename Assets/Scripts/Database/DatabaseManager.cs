using Mono.Data.Sqlite;
using System.Collections.Generic;
using System.Data;
using System.IO;
using UnityEngine;

public class DatabaseManager
{
    private string dbPath;
    private string connectionString;

    public DatabaseManager()
    {
        dbPath = Path.Combine(Application.persistentDataPath, "usuarios.db");
        connectionString = "URI=file:" + dbPath;

        CrearTabla();
        Debug.Log("Base de datos lista en: " + dbPath);
        InsertarObjetosBase();
    }

    private void CrearTabla()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string sql = @"
            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE,
                password TEXT,
                avatar_id INTEGER
            );

            CREATE TABLE IF NOT EXISTS objetos (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                nombre TEXT,
                acumulable INTEGER
            );

            CREATE TABLE IF NOT EXISTS inventario (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                usuario_id INTEGER,
                objeto_id INTEGER,
                cantidad INTEGER,
                FOREIGN KEY(usuario_id) REFERENCES usuarios(id),
                FOREIGN KEY(objeto_id) REFERENCES objetos(id)
            );";

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }

    private void InsertarObjetosBase()
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT OR IGNORE INTO objetos (id, nombre, acumulable) VALUES (1, 'Libro', 0);
                INSERT OR IGNORE INTO objetos (id, nombre, acumulable) VALUES (2, 'Dinero', 1);
                INSERT OR IGNORE INTO objetos (id, nombre, acumulable) VALUES (3, 'Viagra', 0);";
                cmd.ExecuteNonQuery();
            }
        }
    }

    public bool Registrar(string user, string pass, int avatarId)
    {
        if (ExisteUsuario(user)) return false;

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "INSERT INTO usuarios (username, password, avatar_id) VALUES (@u, @p, @a)";
                cmd.Parameters.Add(new SqliteParameter("@u", user));
                cmd.Parameters.Add(new SqliteParameter("@p", pass));
                cmd.Parameters.Add(new SqliteParameter("@a", avatarId));
                cmd.ExecuteNonQuery();
            }
        }

        return true;
    }

    public bool Login(string user, string pass)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT COUNT(*) FROM usuarios WHERE username=@u AND password=@p";
                cmd.Parameters.Add(new SqliteParameter("@u", user));
                cmd.Parameters.Add(new SqliteParameter("@p", pass));

                long count = (long)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }

    private bool ExisteUsuario(string user)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT COUNT(*) FROM usuarios WHERE username=@u";
                cmd.Parameters.Add(new SqliteParameter("@u", user));

                long count = (long)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }

    public int GetAvatarId(string user)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT avatar_id FROM usuarios WHERE username=@u";
                cmd.Parameters.Add(new SqliteParameter("@u", user));

                object result = cmd.ExecuteScalar();
                if (result != null)
                    return int.Parse(result.ToString());
            }
        }

        return 0;
    }

    public int GetUserId(string username)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT id FROM usuarios WHERE username=@u";
                cmd.Parameters.Add(new SqliteParameter("@u", username));
                return System.Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }

    public void AddItem(int userId, int objetoId)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT cantidad FROM inventario WHERE usuario_id=@uid AND objeto_id=@oid";
                cmd.Parameters.Add(new SqliteParameter("@uid", userId));
                cmd.Parameters.Add(new SqliteParameter("@oid", objetoId));

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    int cantidad = System.Convert.ToInt32(result) + 1;

                    cmd.CommandText = "UPDATE inventario SET cantidad=@c WHERE usuario_id=@uid AND objeto_id=@oid";
                    cmd.Parameters.Add(new SqliteParameter("@c", cantidad));
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd.CommandText = "INSERT INTO inventario (usuario_id, objeto_id, cantidad) VALUES (@uid, @oid, 1)";
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public void ClearInventario(int userId) // metodo anterior, ya que pensaba que v¡con vaciar valía
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM inventario WHERE usuario_id=@uid";
                cmd.Parameters.Add(new SqliteParameter("@uid", userId));
                cmd.ExecuteNonQuery();
            }
        }
    }

    public List<InventoryItem> GetInventario(int userId)
    {
        List<InventoryItem> lista = new List<InventoryItem>();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
            SELECT o.id, o.nombre, i.cantidad
            FROM inventario i
            JOIN objetos o ON i.objeto_id = o.id
            WHERE i.usuario_id = @uid";

                cmd.Parameters.Add(new SqliteParameter("@uid", userId));

                using (IDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        InventoryItem item = new InventoryItem();
                        item.objetoId = reader.GetInt32(0);
                        item.nombre = reader.GetString(1);
                        item.cantidad = reader.GetInt32(2);

                        lista.Add(item);
                    }
                }
            }
        }

        return lista;
    }

    public void UpdateItemCantidad(int userId, int objetoId, int nuevaCantidad)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "UPDATE inventario SET cantidad=@c WHERE usuario_id=@uid AND objeto_id=@oid";
                cmd.Parameters.Add(new SqliteParameter("@c", nuevaCantidad));
                cmd.Parameters.Add(new SqliteParameter("@uid", userId));
                cmd.Parameters.Add(new SqliteParameter("@oid", objetoId));

                cmd.ExecuteNonQuery();
            }
        }
    }

    public void DeleteItem(int userId, int objetoId)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM inventario WHERE usuario_id=@uid AND objeto_id=@oid";
                cmd.Parameters.Add(new SqliteParameter("@uid", userId));
                cmd.Parameters.Add(new SqliteParameter("@oid", objetoId));

                cmd.ExecuteNonQuery();
            }
        }
    }

    public List<string> GetAllUsers()
    {
        List<string> users = new List<string>();

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT username FROM usuarios";

                using (IDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(reader.GetString(0));
                    }
                }
            }
        }

        return users;
    }

    public void DeleteUser(string username)
    {
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM usuarios WHERE username=@u";
                cmd.Parameters.Add(new SqliteParameter("@u", username));

                cmd.ExecuteNonQuery();
            }
        }
    }
}
