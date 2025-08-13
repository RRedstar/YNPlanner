using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBConnect.Class
{
    class Employe
    {
        [BsonId] 
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        [BsonElement("name")]
        public string Name { get; set; }
        [BsonElement("first_name")]
        public string FirstName { get; set; }
        [BsonElement("role")]
        public string Role { get; set; }
        [BsonElement("email")]
        public string Email { get; set; }
        [BsonElement("tel")]
        public string Tel { get; set; }
        [BsonElement("adress")]
        public string Adress { get; set; }
        [BsonElement("rib")]
        public double RIB { get; set; }
    }
}
