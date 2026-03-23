using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageCustomerType
{
	public interface ICustomerTypeService
	{
		Task<Response> AddCustomerType(List<CustomerTypeModel> cusType);
		Task<Response> UpdateCustomerType(List<CustomerTypeModel> cusType);
		Task<Response> DeleteCustomerType(List<CustomerTypeModel> cusType);
		Task<List<CustomerTypeModel>> GetAllCustomerType();
	}
}
