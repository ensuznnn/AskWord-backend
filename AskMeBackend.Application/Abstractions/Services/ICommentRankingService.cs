using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface ICommentRankingService
    {
        double CalculateHotScore(int likeCount, DateTime createdAt);
    }
}
