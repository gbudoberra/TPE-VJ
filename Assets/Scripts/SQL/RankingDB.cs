using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class RankingDB : Database
{
    public RankingDB() : base()
    {
        // DropTable(); //only for testing purposes
        CreateTable();
    }

    private void DropTable()
    {
        string query = "DROP TABLE IF EXISTS Ranking;";
        QueryPostToDB(query);
    }

    private void CreateTable()
    {
        string query = @"CREATE TABLE IF NOT EXISTS Ranking (
                       Id INTEGER PRIMARY KEY AUTOINCREMENT, 
                       Name TEXT NOT NULL, 
                       Score INTEGER NOT NULL);";
        QueryPostToDB(query);
    }

    public void InsertRanking(RankingModel model)
    {
        string query = $"INSERT INTO Ranking (Name, Score) VALUES ('{model.Name}', {model.Score});";
        QueryPostToDB(query);
    }

    public List<RankingModel> GetAllRecords()
    {
        List<RankingModel> rankings = new List<RankingModel>();
        string query = $"SELECT Id, Name, Score FROM Ranking;";

        try
        {
            dbConnection.Open();
            IDbCommand dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandText = query;
            IDataReader reader = dbCommand.ExecuteReader();

            while (reader.Read())
            {
                RankingModel model = new RankingModel
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Score = reader.GetInt32(2)
                };
                rankings.Add(model);
            }

            reader.Close();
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
        return rankings;
    }

    public RankingModel GetRecordById(int id)
    {
        RankingModel model = null;
        string query = $"SELECT Id, Name, Score FROM Ranking WHERE Id = {id};";

        try
        {
            dbConnection.Open();
            IDbCommand dbCommand = dbConnection.CreateCommand();
            dbCommand.CommandText = query;
            IDataReader reader = dbCommand.ExecuteReader();

            if (reader.Read())
            {
                model = new RankingModel
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Score = reader.GetInt32(2)
                };
            }

            reader.Close();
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
        return model;
    }

}