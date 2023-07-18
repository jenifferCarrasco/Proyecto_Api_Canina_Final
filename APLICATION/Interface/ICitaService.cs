using System;
using System.Threading.Tasks;

namespace APLICATION.Interface
{
	public interface ICitaService
	{
		Task<bool> EnviarConfirmacion(Guid citaId);
	}
}
