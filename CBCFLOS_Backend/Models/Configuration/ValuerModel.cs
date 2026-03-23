namespace CBCFLOS_Backend.Models.Configuration
{
	public class ValuerContact
	{
        public int ValuerId { get; set; }
        public string? ContactNo { get; set; }
		public string? IsPrimary { get; set; }
	}
	public class ValuerModel
    {
        public int ValuerId { get; set; }
        public string? ValuerName { get; set; }
        public string? ValuerEmail { get; set; }
        public string? ValuerAddress { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
		public List<ValuerContact> Contacts { get; set; }
	}
}
