using Dapper.Contrib.Extensions;

namespace EntitiyLayer.Entities
{
    [Table("Notifications")]
    public class Notification
    {
        [Dapper.Contrib.Extensions.Key]
        public int Id { get; set; }        
        public int UserId { get; set; }
        [Write(false)]
        public User User { get; set; }         
        public string Title { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; } 
        public string ActionUrl { get; set; }         
        public bool IsRead { get; set; } = false; 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }
    }
}
