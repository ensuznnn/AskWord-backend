using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.DTOs.Word
{
    public record WordDto(string Id, string? Text, string? Description, string? Language);
    public record CreateWordDto(string Id, string Text, string Description, string Language);
    public record CreateWordResponseDto(string Id, string Text, string Description, string Language);
    public record UpdateWordDto(string Text, string Description, string Language);
    public record DeleteWordDto(string Id);
    public record DeleteWordResponseDto(string Id);
}
