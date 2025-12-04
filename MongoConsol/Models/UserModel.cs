using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace MongoConsol.Models
{
    public class UserModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public Adress UserAdress { get; set; }
        public int Age { get; set; }


        public UserModel(string name, Adress userAdress, int age)
        {
            Name = name;
            UserAdress = userAdress;
            Age = age;
        }

    }
}
