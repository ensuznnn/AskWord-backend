using System;
using System.Collections.Generic;

namespace AskMeBackend.Application.DTOs.Comment
{

    public record AddCommentDto(Guid WordId,string Text,Guid? ParentCommentId = null);

    public record CommentPreviewDto(Guid Id,string Text,string UserName,string UserId,DateTime CreatedAt,bool isDeleted,int ReplyCount);

    public record CommentResponseDto(Guid Id,string Text,Guid WordId,string UserId,string UserName,DateTime CreatedAt,bool isDeleted,Guid? ParentCommentId,int ReplyCount,int LikeCount,List<CommentPreviewDto> PreviewReplies,List<CommentResponseDto> Replies,double HotScore);

    public record CommentListDto(int Page,int Size,Guid WordId);

    public record CommentRepliesDto(List<CommentResponseDto> Replies,int TotalCount,int Page,int Size);

    public record CommentLikedUserDto(string Id,string UserName);

    public record CommentLikesDto(int Page,int Size,List<CommentLikedUserDto> Users);
}