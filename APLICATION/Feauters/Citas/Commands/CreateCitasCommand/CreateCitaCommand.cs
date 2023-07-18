using APLICATION.Exceptions;
using APLICATION.Interface;
using APLICATION.Wrappers;
using Application.Interface;
using AutoMapper;
using DOMAIN.Canina.Entities;
using DOMAIN.Canina.Enum;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace APLICATION.Feauters.Citas.Commands.CreateCitasCommand
{
	public class CreateCitaCommand : IRequest<Response<Guid>>
	{
		public Guid CentroId { get; set; }
		public Guid VacunadorId { get; set; }
		public Guid CaninoId { get; set; }
		public Guid PropietarioId { get; set; }
		public DateTime FechaCita { get; set; }
		public Horas Hora { get; set; }

	}
	public class CreateCitaCommandHandler : IRequestHandler<CreateCitaCommand, Response<Guid>>
	{

		private readonly IRepositoryAsync<Cita> _repositoryAsync;
		private readonly IMapper _mapper;
		private readonly ICitaService _citaService;

		public CreateCitaCommandHandler(IRepositoryAsync<Cita> repositoryAsync, IMapper mapper = null, ICitaService citaService = null)
		{
			_repositoryAsync = repositoryAsync;
			_mapper = mapper;
			_citaService = citaService;
		}


		public async Task<Response<Guid>> Handle(CreateCitaCommand request, CancellationToken cancellationToken)
		{
			var cita = (await _repositoryAsync.ListAsync(cancellationToken)).FirstOrDefault(
					x => x.CentroId == request.CentroId && x.PropietarioId == request.PropietarioId
				 && x.VacunadorId == request.VacunadorId && x.FechaCita == request.FechaCita
				 && x.Hora == request.Hora.ToString());

			if (cita != null) throw new ApiException("Ya existe una cita creada en esta fecha y hora");

			var newRegister = _mapper.Map<Cita>(request);
			var data = await _repositoryAsync.AddAsync(newRegister);

			var notificacion = await _citaService.EnviarConfirmacion(data.Id);
			string message = notificacion ? "Creada y notificada" : "Creada, pero no se pudo enviar la notificacion";
			return new Response<Guid>(data.Id,message );
		}
	}
}
