using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System;

namespace AskMeBackend.Application.Features.Word.Queries.GetWordById
{
    public record GetWordByIdQuery(Guid Id) : IRequest<Result<WordDto>>;
}