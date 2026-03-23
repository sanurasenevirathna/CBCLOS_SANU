namespace CBCFLOS_Backend.Models.Configuration
{
    public class DAGroupWorkflow
    {
        public class DAGroupWorkFlowDisplay 
        {
         public int intId {  get; set; }
         public string? GroupName { get; set; }
         public string? AddedBy { get; set; }
         public string? AddedDate { get; set; }
         public string? Status { get; set; }
         public string? StatusDescription { get; set; }
        }

        public class DAGRoupDTO 
        {
            public int intId { get; set; }
            public string? Status { get; set; }
            public string? Remark { get; set; }
        }
    }
}
