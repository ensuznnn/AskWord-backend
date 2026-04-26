using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.DTOs
{
 
    public record NotificationDto(Guid Id,string Message,bool IsRead,DateTime CreatedAt);
    public record CreateNotificationDto(Guid WordId,string FromUserId,string Message,string CommentContent);
    public record CreateNotificationResponseDto(Guid? Id,bool Succeeded,string Message="");
    public record NotificationResponseDto(Guid Id,Guid WordId,string Message,bool IsRead,string FromUserName,string WordMessage,string? CommentContent,DateTime CreatedAt);
}


