using APLICATION.Interface;
using Microsoft.EntityFrameworkCore;
using PERSISTENCE.Canina.Context;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PERSISTENCE.Canina.Services
{
	internal class CitaService : ICitaService
	{
		private readonly IEmailService _emailService;
		private readonly ApplicationDbContext _applicationDbContext;
		public CitaService(IEmailService emailService, ApplicationDbContext applicationDbContext)
		{
			_emailService = emailService;
			_applicationDbContext = applicationDbContext;
		}

		public async Task<bool> EnviarConfirmacion(Guid citaId)
		{
			var data = await _applicationDbContext.Citas
				.Where(x => x.Id == citaId)
				.Include(x => x.Propietario)
				.ThenInclude(x=>x.Usuario)
				.Include(x => x.Canino)
				.FirstOrDefaultAsync();

			var template = "<!DOCTYPE html><html><head><meta charset='UTF-8'><title>Confirmación de cita para tu canino</title><style>body{font-family:Arial,sans-serif;margin:0;padding:0;background-color:#f2f2f2}.container{max-width:600px;margin:0 auto;padding:20px;background-color:#fff;border-radius:8px;box-shadow:0 0 10px rgba(0,0,0,.1)}h1{color:#333;margin-top:0;text-align:center}table{width:100%;margin-top:20px;border-collapse:collapse}td,th{padding:10px;border-bottom:1px solid #ccc}th{text-align:left}.footer{margin-top:20px;text-align:center;color:#888}</style></head><body><div class='container'><h1>Confirmación de cita para tu canino</h1><p>Estimado(a) {{propietario}},</p><p>Gracias por programar una cita para tu canino. A continuación, se detallan los datos de la cita:</p><table><tr><th>Fecha:</th><td>{{fecha}}</td></tr><tr><th>Hora:</th><td>{{hora}}</td></tr><tr><th>Nombre del Canino:</th><td>{{canino}}</td></tr><tr><th>Servicio Solicitado:</th><td>Vacunación</td></tr></table><p>Si necesitas cancelar o reprogramar la cita, dirigete al sistema web y en el apartado de citas, puedes hacer tu modificación.</p><p>¡Esperamos verte pronto con tu querido canino!</p><div class='footer'><p>Atentamente,</p><p>DogApp</p></div></div></body></html>";
			template = template.Replace("{{propietario}}", $"{data.Propietario.Nombre} {data.Propietario.Apellido}".ToUpper());
			template = template.Replace("{{fecha}}", data.FechaCita.ToString("d"));
			template = template.Replace("{{hora}}", data.Hora.Replace("H","",StringComparison.InvariantCultureIgnoreCase));
			template = template.Replace("{{canino}}", data.Canino.Nombre.ToUpper());

			var subject = "Confirmacion de cita".ToUpper();
			var email = data.Propietario.Usuario.Email;

			return await _emailService.SendEmailAsync(email, subject, template);
		}
	}
}
