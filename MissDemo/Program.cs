using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace MissDemo
{
    [Serializable]
    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
    }
    public  class Program
    {
        static void Main(string[] args)
        {
            
            Country country = new Country()
            {
                CountryId = 1,
                CountryName = "India"

            };
            XmlSerializer serializer = new XmlSerializer(typeof(Country));
            string FilePath = @"c:\Practice\Country.xml";
            FileStream fileStream = new FileStream(FilePath,FileMode.Create, FileAccess.Write);
            serializer.Serialize(fileStream, country);
            fileStream.Close();


        }
    }
}
