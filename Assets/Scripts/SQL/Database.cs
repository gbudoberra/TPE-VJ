using System.Data;
using UnityEngine;
using Mono.Data.Sqlite;

public class Database
{
    private string _connectionPath;
    protected IDbConnection dbConnection;

    protected Database()
    {
        _connectionPath = $"URI=file:{Application.dataPath}/Scripts/SQL/GameDb.s3db";
        // dbConnection = new SQLiteConnection(_connectionPath);
        dbConnection = new SqliteConnection(_connectionPath);
    }
    
    protected void QueryPostToDB(string query)
    {
        try
        {
            dbConnection.Open();
            IDbCommand dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandText = query;
            dbCommand.ExecuteReader();
            dbCommand.Dispose();
            dbCommand = null;
        }
        catch (System.Exception e)
        {
            Debug.LogError(e.Message);
            throw e;
        }
        finally
        {
            dbConnection.Close();
        }
    }
}