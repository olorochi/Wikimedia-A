using System.Reflection;
using System.Web.Hosting;
using Wikimedia.Models;

namespace DAL
{
    public sealed class DB
    {
        private static readonly DB instance = new DB();
        public static DB Instance  { get { return instance; } }
        public static Repository<Media> Media { get; set; } = new Repository<Media>();
    }
}
