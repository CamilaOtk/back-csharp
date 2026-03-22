using Example.Application.Interfaces;
using Example.Application.Interfaces.Mapper.Scrum;
using Example.Domain.Core.Interfaces.Services.Scrum;

namespace Example.Application
{
    public class ScrumApplication : IScrumApplication
    {
        private readonly IScrumCardService scrumCardService;
        private readonly IScrumListService scrumListService;
        private readonly IScrumLabelService scrumLabelService;
        private readonly IScrumBoardService scrumBoardService;
        private readonly IScrumMemberService scrumMemberService;
        private readonly IScrumActivityService scrumActivityService;
        private readonly IScrumChecklistService scrumChecklistService;
        private readonly IScrumCardLabelService scrumCardLabelService;
        private readonly IScrumCardMemberService scrumCardMemberService;
        private readonly IScrumAttachmentService scrumAttachmentService;
        private readonly IScrumBoardMemberService scrumBoardMemberService;
        private readonly IScrumChecklistItemService scrumChecklistItemService;

        // MAPPER
        private readonly IScrumListMapper scrumListMapper;
        private readonly IScrumCardMapper scrumCardMapper;
        private readonly IScrumLabelMapper scrumLabelMapper;
        private readonly IScrumBoardMapper scrumBoardMapper;
        private readonly IScrumMemberMapper scrumMemberMapper;
        private readonly IScrumActivityMapper scrumActivityMapper;
        private readonly IScrumChecklistMapper scrumChecklistMapper;
        private readonly IScrumCardLabelMapper scrumCardLabelMapper;
        private readonly IScrumCardMemberMapper scrumCardMemberMapper;
        private readonly IScrumAttachmentMapper scrumAttachmentMapper;
        private readonly IScrumBoardMemberMapper scrumBoardMemberMapper;
        private readonly IScrumChecklistItemMapper scrumChecklistItemMapper;

        public ScrumApplication(
            IScrumCardService scrumCardService, 
            IScrumListService scrumListService, 
            IScrumBoardService scrumBoardService, 
            IScrumLabelService scrumLabelService, 
            IScrumMemberService scrumMemberService, 
            IScrumActivityService scrumActivityService, 
            IScrumChecklistService scrumChecklistService, 
            IScrumCardLabelService scrumCardLabelService, 
            IScrumCardMemberService scrumCardMemberService, 
            IScrumAttachmentService scrumAttachmentService, 
            IScrumBoardMemberService scrumBoardMemberService, 
            IScrumChecklistItemService scrumChecklistItemService, 
            
            // MAPPER
            IScrumCardMapper scrumCardMapper, 
            IScrumListMapper scrumListMapper, 
            IScrumLabelMapper scrumLabelMapper, 
            IScrumBoardMapper scrumBoardMapper, 
            IScrumMemberMapper scrumMemberMapper,
            IScrumActivityMapper scrumActivityMapper, 
            IScrumChecklistMapper scrumChecklistMapper, 
            IScrumCardLabelMapper scrumCardLabelMapper, 
            IScrumCardMemberMapper scrumCardMemberMapper, 
            IScrumAttachmentMapper scrumAttachmentMapper, 
            IScrumBoardMemberMapper scrumBoardMemberMapper, 
            IScrumChecklistItemMapper scrumChecklistItemMapper 
            )
        {
            this.scrumCardService = scrumCardService;
            this.scrumListService = scrumListService;
            this.scrumBoardService = scrumBoardService;
            this.scrumLabelService = scrumLabelService;
            this.scrumMemberService = scrumMemberService;
            this.scrumActivityService = scrumActivityService;
            this.scrumChecklistService = scrumChecklistService;
            this.scrumCardLabelService = scrumCardLabelService;
            this.scrumCardMemberService = scrumCardMemberService;
            this.scrumAttachmentService = scrumAttachmentService;
            this.scrumBoardMemberService = scrumBoardMemberService;
            this.scrumChecklistItemService = scrumChecklistItemService;

            // MAPPER
            this.scrumCardMapper = scrumCardMapper;
            this.scrumListMapper = scrumListMapper;
            this.scrumBoardMapper = scrumBoardMapper;
            this.scrumLabelMapper = scrumLabelMapper;
            this.scrumMemberMapper = scrumMemberMapper;
            this.scrumActivityMapper = scrumActivityMapper;
            this.scrumCardLabelMapper = scrumCardLabelMapper;
            this.scrumChecklistMapper = scrumChecklistMapper;
            this.scrumAttachmentMapper = scrumAttachmentMapper;
            this.scrumCardMemberMapper = scrumCardMemberMapper;
            this.scrumBoardMemberMapper = scrumBoardMemberMapper;
            this.scrumChecklistItemMapper = scrumChecklistItemMapper;
        }
    }
}
