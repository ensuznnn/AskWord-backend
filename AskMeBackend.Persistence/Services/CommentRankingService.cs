using AskMeBackend.Application.Abstractions.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Persistence.Services
{
    public class CommentRankingService : ICommentRankingService
    {
        public double CalculateHotScore(int likeCount, DateTime createdAt)
        {
            var hours = (DateTime.Now - createdAt).TotalHours;
            return likeCount/Math.Pow(hours+2,1.5);
        }
    }
}
