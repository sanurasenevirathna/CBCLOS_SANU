using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageCustomerType
{
	public class CustomerTypeService : ICustomerTypeService
	{
		private readonly IStorageBroker _storageBroker;

		public CustomerTypeService(IStorageBroker storageBroker)
		{
			_storageBroker = storageBroker;
		}
		public async Task<Response> AddCustomerType(List<CustomerTypeModel> cusType)
		{
			try
			{
				Response response = await _storageBroker.AddCustomerType(cusType);
				return response;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<Response> UpdateCustomerType(List<CustomerTypeModel> cusType)
		{
			try
			{
				Response response = await _storageBroker.UpdateCustomerType(cusType);
				return response;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<Response> DeleteCustomerType(List<CustomerTypeModel> cusType)
		{
			try
			{
				Response response = await _storageBroker.DeleteCustomerType(cusType);
				return response;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<List<CustomerTypeModel>> GetAllCustomerType()
		{
			try
			{
				List<CustomerTypeModel> lstCusTyp = await _storageBroker.GetAllCustomerType();
				return lstCusTyp;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
