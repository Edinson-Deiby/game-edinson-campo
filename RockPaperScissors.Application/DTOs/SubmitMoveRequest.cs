using RockPaperScissors.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace RockPaperScissors.Application.DTOs
{
    public class SubmitMoveRequest
    {
        public Guid PlayerId { get; set; }
        public Move Move { get; set; }
    }
}
