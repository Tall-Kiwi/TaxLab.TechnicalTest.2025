using System.ComponentModel.DataAnnotations;

namespace Data
{
    public class EntityBase
    {
        public int Id { get; set; }

        // For concurrency checks with SQL Server - unfortunately not supported in Sqlite
        // - similar functionality can be created using triggers etc. 
        //[Timestamp] 
        //public byte[] RowVersion { get; set; }
    }
}
