namespace WebApplication6.Model
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhNumber { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int HierarchyIndex { get; set; }
        public int HierarchyOrder { get; set; }
        public int IsActive { get; set; }
        public DateTime CreatedDateTime { get; set; }



    }
}
