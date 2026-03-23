namespace CBCFLOS_Backend.Models.Configuration
{
    public class WorkFlowConfigModel
    {
        public int WorkFlowId { get; set; }
        public string? WorkFlowName { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public string? CurrentStage { get; set; }
        public string? CurrentStageDesc { get; set; }
		public List<WorkFlowSequence> FlowSequence { get; set; }
    }
    public class WorkFlowSequence
    {
        public int WorkFlowId { get; set; }
        public int WorkFlowSeq { get; set; }
        public int DAGroupId { get; set; }
        public string? DAGroup { get; set; }
    }
    public class WorkFlowApproval
    {
        public int WorkFlowId { get; set; }
        public string? Status { get; set; }
        public string? Remark { get; set; }
    }
}
