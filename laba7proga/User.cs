using System.Collections.Generic;

namespace Lab7ORM.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}