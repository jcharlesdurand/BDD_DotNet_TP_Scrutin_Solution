using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectionLibrary
{
    public class Round
    {
        private readonly Dictionary<string, int> _votes = new();

        public int Number { get; }
        public IReadOnlyList<Candidate> Candidates { get; }
        public int BlankVotes { get; private set; }
        public bool IsClosed { get; private set; }
        public IReadOnlyList<CandidateResult> Results { get; private set; } = new List<CandidateResult>();

        public Round(int number, IReadOnlyList<Candidate> candidates)
        {
            Number = number;
            Candidates = candidates;
        }

        public void CastVotes(IReadOnlyDictionary<string, int> votes)
        {
            foreach (var entry in votes)
                _votes[entry.Key] = entry.Value;
        }

        public void CastBlankVotes(int count) => BlankVotes = count;

        public void Close()
        {
            // Blank votes are excluded from the expressed-votes denominator.
            int expressed = _votes.Values.Sum();
            var results = new List<CandidateResult>();
            foreach (var candidate in Candidates)
            {
                int votes = _votes.TryGetValue(candidate.Name, out var v) ? v : 0;
                decimal percentage = expressed == 0 ? 0m : Math.Round((decimal)votes / expressed * 100m, 2);
                results.Add(new CandidateResult(candidate, votes, percentage));
            }
            Results = results;
            IsClosed = true;
        }
    }
}
