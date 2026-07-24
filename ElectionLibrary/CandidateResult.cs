using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectionLibrary
{
    public class CandidateResult
    {
        public Candidate Candidate { get; }
        public int Votes { get; }
        public decimal Percentage { get; }

        public CandidateResult(Candidate candidate, int votes, decimal percentage)
        {
            Candidate = candidate;
            Votes = votes;
            Percentage = percentage;
        }
    }
}
