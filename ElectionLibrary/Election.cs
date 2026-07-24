using System.Text;

namespace ElectionLibrary
{
    public class Election
    {
        private const int MaxRounds = 2;
        private const decimal AbsoluteMajorityThreshold = 50m;

        private readonly List<Candidate> _candidates = new();
        private readonly List<Round> _rounds = new();

        public Round CurrentRound => _rounds[^1];

        public Candidate? Winner { get; private set; }
        public bool HasWinner => Winner is not null;
        public bool AnotherRoundPossible { get; private set; }
        public IReadOnlyList<Candidate> QualifiedCandidates { get; private set; } = new List<Candidate>();

        public void AddCandidates(IEnumerable<Candidate> candidates) => _candidates.AddRange(candidates);

        public void OpenRound()
        {
            var participants = _rounds.Count == 0 ? (IReadOnlyList<Candidate>)_candidates : QualifiedCandidates;
            _rounds.Add(new Round(_rounds.Count + 1, participants));
        }

        public void AddVotes(IReadOnlyDictionary<string, int> votes) => CurrentRound.CastVotes(votes);

        public void AddBlankVotes(int count) => CurrentRound.CastBlankVotes(count);

        public void Close()
        {
            var round = CurrentRound;
            round.Close();

            var ranked = Rank(round.Results);
            bool isLastRound = round.Number >= MaxRounds;

            if (!isLastRound)
            {
                if (ranked[0].Percentage > AbsoluteMajorityThreshold)
                {
                    Winner = ranked[0].Candidate;
                    AnotherRoundPossible = false;
                    QualifiedCandidates = new List<Candidate>();
                    return;
                }

                Winner = null;
                QualifiedCandidates = ranked.Take(2).Select(r => r.Candidate).ToList();
                AnotherRoundPossible = true;
                return;
            }

            // Last round: highest score wins; a tie on top means no winner.
            AnotherRoundPossible = false;
            QualifiedCandidates = new List<Candidate>();
            Winner = ranked.Count >= 2 && ranked[0].Percentage == ranked[1].Percentage
                ? null
                : ranked[0].Candidate;
        }

        // Ties are broken by age: the oldest candidate ranks first.
        private static List<CandidateResult> Rank(IReadOnlyList<CandidateResult> results) =>
            results
                .OrderByDescending(r => r.Votes)
                .ThenBy(r => r.Candidate.DateOfBirth)
                .ToList();
    }
}
