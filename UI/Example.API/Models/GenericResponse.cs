using Example.Infrastruture.Notification;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Example.API.Models
{
    public class GenericResponse
    {
        public GenericResponse()
        {
        }

        public GenericResponse(dynamic data)
        {
            Success = true;
            Data = data;
        }

        public GenericResponse(bool sucesso, string mensagem)
        {
            Success = sucesso;
            Message = mensagem;
        }

        public GenericResponse(bool sucesso, dynamic data)
        {
            Success = sucesso;
            Data = data;
        }

        public GenericResponse(IReadOnlyCollection<Notification> notifications)
        {
            Success = false;
            Data = notifications.Select(n => n.Value);
        }

        public GenericResponse(IReadOnlyCollection<Notification> notifications, string mensagem)
        {
            Success = false;
            Data = notifications.Select(n => n.Value);
            Message = mensagem;
        }

        public GenericResponse(Exception e)
        {
            Success = false;
            Data = new List<string> { e.Message };
        }

        public GenericResponse(bool sucesso, dynamic data, string mensagem)
        {
            Success = sucesso;
            Data = data;
            Message = mensagem;
        }

        public bool Success { get; set; } = false;

        public string Message { get; set; }

        public dynamic Data { get; set; }
    }
}