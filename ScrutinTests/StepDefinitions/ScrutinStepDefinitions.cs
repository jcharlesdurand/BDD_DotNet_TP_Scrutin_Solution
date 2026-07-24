using ElectionLibrary;
using System.Globalization;

namespace ScrutinTests.StepDefinitions
{
    [Binding]
    public sealed class ScrutinStepDefinitions
    {
        private readonly Election _election = new();

        [Given(@"les candidats suivants")]
        public void GivenLesCandidatsSuivants(DataTable dataTable)
        {
            var candidates = dataTable.Rows.Select(row => new Candidate(
                row["Nom"],
                DateTime.Parse(row["DateDeNaissance"], CultureInfo.InvariantCulture)));

            _election.AddCandidates(candidates);
        }

        [Given(@"le tour de scrutin est ouvert")]
        [When(@"un nouveau tour de scrutin est ouvert")]
        public void OuvrirTour()
        {
            _election.OpenRound();
        }

        [Given(@"le vote des electeurs est le suivant")]
        [When(@"le vote des electeurs est le suivant")]
        public void VoteDesElecteurs(DataTable dataTable)
        {
            var votes = dataTable.Rows.ToDictionary(
                row => row["Nom"],
                row => int.Parse(row["Nombre de vote"], CultureInfo.InvariantCulture));

            _election.AddVotes(votes);
        }

        [Given(@"il y a {int} votes blancs")]
        public void GivenVotesBlancs(int count)
        {
            _election.AddBlankVotes(count);
        }

        [When(@"le scrutin est clôturé")]
        public void WhenLeScrutinEstCloture()
        {
            _election.Close();
        }

        [Then(@"le vainqueur du scrutin est (.+)")]
        public void ThenLeVainqueurEst(string name)
        {
            Assert.IsTrue(_election.HasWinner);
            Assert.AreEqual(name, _election.Winner!.Name);
        }

        [Then(@"il n'y a pas de vainqueur")]
        public void ThenPasDeVainqueur()
        {
            Assert.IsFalse(_election.HasWinner);
        }

        [Then(@"tant que le scrutin n'est pas clôturé, aucun vainqueur ne peut être désigné")]
        public void ThenAucunVainqueurAvantCloture()
        {
            Assert.IsFalse(_election.CurrentRound.IsClosed);
            Assert.IsFalse(_election.HasWinner);
        }

        [Then(@"le résultat du scrutin est le suivant")]
        public void ThenLeResultat(DataTable dataTable)
        {
            var results = _election.CurrentRound.Results;
            foreach (var row in dataTable.Rows)
            {
                var result = results.Single(r => r.Candidate.Name == row["Nom"]);
                Assert.AreEqual(int.Parse(row["Nombre de vote"], CultureInfo.InvariantCulture), result.Votes);
                Assert.AreEqual(decimal.Parse(row["pourcentage"], CultureInfo.InvariantCulture), result.Percentage);
            }
        }

        [Then(@"un autre tour de scrutin est possible")]
        public void ThenAutreTourPossible()
        {
            Assert.IsTrue(_election.AnotherRoundPossible);
        }

        [Then(@"aucun autre tour de scrutin n'est possible")]
        public void ThenAucunAutreTour() 
        {
            Assert.IsFalse(_election.AnotherRoundPossible);
        }

        [Then(@"les candidats suivants sont qualifiés")]
        public void ThenCandidatsQualifies(DataTable dataTable)
        {
            var expected = dataTable.Rows.Select(r => r["Nom"]).ToList();
            var actual = _election.QualifiedCandidates.Select(c => c.Name).ToList();
            CollectionAssert.AreEqual(expected, actual);
        }

        [Then(@"le nombre de votes blancs pour ce tour est {int}")]
        public void ThenNombreVotesBlancs(int count) 
        {
            Assert.AreEqual(count, _election.CurrentRound.BlankVotes);
        }
    }
}
