using Autofac;
using Example.Application;
using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper;
using Example.Application.Interfaces.Mapper.Scrum;
using Example.Application.Mapper;
using Example.Application.Mapper.Scrum;
using Example.Domain.Core.Interfaces.Repositories;
using Example.Domain.Core.Interfaces.Repositories.Scrum;
using Example.Domain.Core.Interfaces.Services;
using Example.Domain.Core.Interfaces.Services.Scrum;
using Example.Domain.Services;
using Example.Domain.Services.Scrum;
using Example.Infrastruture.Data.Repositories;
using Example.Infrastruture.Data.Repositories.Scrum;

namespace Example.Infrastruture.CrossCutting.IOC
{
    internal class ConfigurationIOC
    {
        public static void Load(ContainerBuilder builder)
        {
            #region IOC

            #region Application
            builder.RegisterType<UserApplication>().As<IUserApplication>();
            builder.RegisterType<HtmlPDFApplication>().As<IHtmlPDFApplication>();
            builder.RegisterType<EmailApplication>().As<IEmailApplication>();
            builder.RegisterType<EmailActionApplication>().As<IEmailActionApplication>();
            builder.RegisterType<ScrumApplication>().As<IScrumApplication>();

            #endregion Application

            #region Service
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<HtmlPDFService>().As<IHtmlPDFService>();
            builder.RegisterType<EmailService>().As<IEmailService>();
            builder.RegisterType<EmailActionService>().As<IEmailActionService>();

            // SCRUM
            builder.RegisterType<ScrumActivityService>().As<IScrumActivityService>();
            builder.RegisterType<ScrumAttachmentService>().As<IScrumAttachmentService>();
            builder.RegisterType<ScrumBoardMemberService>().As<IScrumBoardMemberService>();
            builder.RegisterType<ScrumBoardService>().As<IScrumBoardService>();
            builder.RegisterType<ScrumCardLabelService>().As<IScrumCardLabelService>();
            builder.RegisterType<ScrumCardMemberService>().As<IScrumCardMemberService>();
            builder.RegisterType<ScrumCardService>().As<IScrumCardService>();
            builder.RegisterType<ScrumChecklistItemService>().As<IScrumChecklistItemService>();
            builder.RegisterType<ScrumChecklistService>().As<IScrumChecklistService>();
            builder.RegisterType<ScrumLabelService>().As<IScrumLabelService>();
            builder.RegisterType<ScrumListService>().As<IScrumListService>();
            builder.RegisterType<ScrumMemberService>().As<IScrumMemberService>();
            #endregion Service

            #region Repository
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<HtmlPDFRepository>().As<IHtmlPDFRepository>();
            builder.RegisterType<EmailRepository>().As<IEmailRepository>();
            builder.RegisterType<EmailActionRepository>().As<IEmailActionRepository>();

            // SCRUM
            builder.RegisterType<ScrumActivityRepository>().As<IScrumActivityRepository>();
            builder.RegisterType<ScrumAttachmentRepository>().As<IScrumAttachmentRepository>();
            builder.RegisterType<ScrumBoardMemberRepository>().As<IScrumBoardMemberRepository>();
            builder.RegisterType<ScrumBoardRepository>().As<IScrumBoardRepository>();
            builder.RegisterType<ScrumCardLabelRepository>().As<IScrumCardLabelRepository>();
            builder.RegisterType<ScrumCardMemberRepository>().As<IScrumCardMemberRepository>();
            builder.RegisterType<ScrumCardRepository>().As<IScrumCardRepository>();
            builder.RegisterType<ScrumChecklistItemRepository>().As<IScrumChecklistItemRepository>();
            builder.RegisterType<ScrumChecklistRepository>().As<IScrumChecklistRepository>();
            builder.RegisterType<ScrumLabelRepository>().As<IScrumLabelRepository>();
            builder.RegisterType<ScrumListRepository>().As<IScrumListRepository>();
            builder.RegisterType<ScrumMemberRepository>().As<IScrumMemberRepository>();

            #endregion Repository

            #region Mapper
            builder.RegisterType<UserMapper>().As<IUserMapper>();
            builder.RegisterType<HtmlPDFMapper>().As<IHtmlPDFMapper>();
            builder.RegisterType<EmailMapper>().As<IEmailMapper>();
            builder.RegisterType<EmailActionMapper>().As<IEmailActionMapper>();

            // SCRUM
            builder.RegisterType<ScrumActivityMapper>().As<IScrumActivityMapper>();
            builder.RegisterType<ScrumAttachmentMapper>().As<IScrumAttachmentMapper>();
            builder.RegisterType<ScrumBoardMemberMapper>().As<IScrumBoardMemberMapper>();
            builder.RegisterType<ScrumBoardMapper>().As<IScrumBoardMapper>();
            builder.RegisterType<ScrumCardLabelMapper>().As<IScrumCardLabelMapper>();
            builder.RegisterType<ScrumCardMemberMapper>().As<IScrumCardMemberMapper>();
            builder.RegisterType<ScrumCardMapper>().As<IScrumCardMapper>();
            builder.RegisterType<ScrumChecklistItemMapper>().As<IScrumChecklistItemMapper>();
            builder.RegisterType<ScrumChecklistMapper>().As<IScrumChecklistMapper>();
            builder.RegisterType<ScrumLabelMapper>().As<IScrumLabelMapper>();
            builder.RegisterType<ScrumListMapper>().As<IScrumListMapper>();
            builder.RegisterType<ScrumMemberMapper>().As<IScrumMemberMapper>();
            #endregion Mapper

            #endregion IOC
        }
    }
}