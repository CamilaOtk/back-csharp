using Example.Application.DTOs.EmailAction;
using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Entities.Interfaces.Entities;
using Example.Infrastruture.Notification;
using System;
using System.Threading.Tasks;

namespace Example.Application
{
    public class EmailActionApplication : IEmailActionApplication
    {
        private readonly IEmailActionService service;
        private readonly IEmailActionMapper mapper;

        public EmailActionApplication(IEmailActionService service, IEmailActionMapper mapper)
        {
            this.mapper = mapper;
            this.service = service;
        }

        public async Task<EmailActionDto> Add(EmailActionDto obj)
        {
            obj.RegistrationDate = DateTime.UtcNow;
            obj.LastChange = DateTime.UtcNow;

            return mapper.MapperEntityToDto(await service.Add(mapper.MapperDtoToEntity(obj)));
        }

        public async Task<QueryFiltros<EmailActionDto>> Get(int page = 1, int perPage = 10, string filter = null, bool desc = true)
        {
            var count = await service.Count(filter);
            return new QueryFiltros<EmailActionDto>()
            {
                Index = page,
                Total = count,
                Pages = (int)Math.Ceiling((decimal)count / perPage),
                PerPage = perPage,
                Dados = mapper.MapperList(await service.Get(page, perPage, filter, desc))
            };
        }
        public async Task<EmailActionDto> GetById(int id)
        {
            return mapper.MapperEntityToDto(await service.GetById(id));
        }

        public void Remove(int id)
        {
            var data = GetById(id);

            if (data == null)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
            else
                service.Remove(id);
        }

        public async Task Update(EmailActionDto obj)
        {
            var data = await GetById(obj.Id);

            if (data == null)
                Runtime.AddNotification(new Notification(Guid.NewGuid(), "Registro não encontrado", "400"));
            else
            {
                obj.LastChange = DateTime.UtcNow;
                obj.RegistrationDate = data.RegistrationDate;

                await service.Update(mapper.MapperDtoToEntity(obj));
            }
        }




    }
}