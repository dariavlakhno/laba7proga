namespace Lab7ORM.Entities
{
    public class Order : BaseEntity
    {
        public string ProductName { get; set; }
        public int ProductCount { get; set; }
        public long UserId { get; set; }
        public virtual User User { get; set; }
    }
}