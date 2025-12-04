using MongoConsol.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace MongoConsol.Data
{
    public class MongoCrud
    {
        private IMongoDatabase db;
        public MongoCrud(string Database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(Database);
        }



        //Full CRUD

        //C
        public async Task<UserModel> AddUser(string collectionName, UserModel user)
        {
            var collection = db.GetCollection<UserModel>(collectionName);
            await collection.InsertOneAsync(user);
            return user;
        }


        //R
        public async Task<List<UserModel>> GetUserModels(string collectionName)
        {
            var collection = db.GetCollection<UserModel>(collectionName);
            var result = await collection.AsQueryable().ToListAsync();
            return result;
            
        }

        public async Task<UserModel> GetById(string collectionName, string Id)
        {
            var collection = db.GetCollection<UserModel>(collectionName);
            var result = await collection.Find(u => u.Id == Id).FirstOrDefaultAsync();
            return result;
        }


        //U 
        //public async Task UpdateUserInfo(string collectionName, string Id)
        //{
        //    var collection = db.GetCollection<UserModel>(collectionName);
        //    var Filter = Builders<UserModel>.Filter.Eq(u => u.Id, Id);
        //    var Update = Builders<UserModel>.Update.Set(u => u.);
        //    await collection.UpdateOneAsync(Filter, Update);
            
        //}
        public async Task<bool> UpdateUser(string collectionName, string Id, UserModel user)
        {
            var collection = db.GetCollection<UserModel>(collectionName);

            user.Id = Id;

            var result = await collection.ReplaceOneAsync(u => u.Id == Id, user);
            if(result.MatchedCount == 0)
            {
                return false;
            }
            return true;
        }



        //D
        public async Task DeleteUserModel(string collectionName, string Id)
        {
            var collection = db.GetCollection<UserModel>(collectionName);
            await collection.DeleteOneAsync(u => u.Id == Id);
        }
    }
}
