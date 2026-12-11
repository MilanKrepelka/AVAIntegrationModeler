using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Domain.DeploymentReviewAggregate;
using Shouldly;

namespace AVAIntegrationModeler.Domain.Test.DeploymentReviewAggregate;

/// <summary>
/// Unit testy pro agregát DeploymentReview a entitu DeploymentReviewFinding.
/// </summary>
public class DeploymentReviewTests
{
  private static readonly DateTime Now = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
  private static readonly Guid DeploymentId = Guid.NewGuid();

  private static DeploymentReview NewReview(int round = 1, ReviewVerdict verdict = ReviewVerdict.ChangesRequested)
    => new(Guid.NewGuid(), DeploymentId, round, "Claude", verdict, Now);

  [Fact]
  public void Konstruktor_NastaviVlastnosti()
  {
    var id = Guid.NewGuid();
    var review = new DeploymentReview(id, DeploymentId, 2, " Claude ", ReviewVerdict.Approved, Now);

    review.Id.ShouldBe(id);
    review.DeploymentId.ShouldBe(DeploymentId);
    review.Round.ShouldBe(2);
    review.Author.ShouldBe("Claude");
    review.Verdict.ShouldBe(ReviewVerdict.Approved);
    review.CreatedAtUtc.ShouldBe(Now);
    review.Findings.ShouldBeEmpty();
  }

  [Fact]
  public void Konstruktor_PrazdneId_VygenerujeNove()
  {
    var review = new DeploymentReview(Guid.Empty, DeploymentId, 1, "Claude", ReviewVerdict.Approved, Now);
    review.Id.ShouldNotBe(Guid.Empty);
  }

  [Theory]
  [InlineData(0)]
  [InlineData(-1)]
  public void Konstruktor_NeplatneKolo_VyhodiVyjimku(int round)
    => Should.Throw<ArgumentException>(() => new DeploymentReview(Guid.NewGuid(), DeploymentId, round, "Claude", ReviewVerdict.Approved, Now));

  [Fact]
  public void Konstruktor_PrazdnyAutor_VyhodiVyjimku()
    => Should.Throw<ArgumentException>(() => new DeploymentReview(Guid.NewGuid(), DeploymentId, 1, " ", ReviewVerdict.Approved, Now));

  [Fact]
  public void Konstruktor_PrazdneNasazeni_VyhodiVyjimku()
    => Should.Throw<ArgumentException>(() => new DeploymentReview(Guid.NewGuid(), Guid.Empty, 1, "Claude", ReviewVerdict.Approved, Now));

  [Fact]
  public void SetSummary_PrazdnyText_UlozNull()
  {
    var review = NewReview().SetSummary("  ");
    review.Summary.ShouldBeNull();
    review.SetSummary(" Souhrn ").Summary.ShouldBe("Souhrn");
  }

  [Fact]
  public void AddFinding_PridaOtevrenyNalez()
  {
    var review = NewReview();
    var finding = review.AddFinding(Guid.Empty, " D2a ", ReviewFindingSeverity.Error, " Překlep ")
      .SetModel(" Employee ", Guid.Empty)
      .SetFieldName(" Adress ")
      .SetSuggestion(" Address ");

    review.Findings.Count.ShouldBe(1);
    finding.Id.ShouldNotBe(Guid.Empty);
    finding.ReviewId.ShouldBe(review.Id);
    finding.RuleCode.ShouldBe("D2a");
    finding.Message.ShouldBe("Překlep");
    finding.ModelCode.ShouldBe("Employee");
    finding.ModelId.ShouldBeNull();
    finding.FieldName.ShouldBe("Adress");
    finding.Suggestion.ShouldBe("Address");
    finding.Status.ShouldBe(ReviewFindingStatus.Open);
    review.OpenFindingsCount.ShouldBe(1);
  }

  [Theory]
  [InlineData("", "zpráva")]
  [InlineData("D2", " ")]
  public void AddFinding_ChybiPravidloNeboZprava_VyhodiVyjimku(string rule, string message)
    => Should.Throw<ArgumentException>(() => NewReview().AddFinding(Guid.Empty, rule, ReviewFindingSeverity.Error, message));

  [Fact]
  public void AddFinding_DuplicitniId_VyhodiVyjimku()
  {
    var review = NewReview();
    var id = Guid.NewGuid();
    review.AddFinding(id, "A1", ReviewFindingSeverity.Error, "x");
    Should.Throw<ArgumentException>(() => review.AddFinding(id, "A2", ReviewFindingSeverity.Error, "y"));
  }

  [Fact]
  public void ChangeFindingStatus_ZmeniStavAPoznamku()
  {
    var review = NewReview();
    var finding = review.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Warning, "x");

    review.ChangeFindingStatus(finding.Id, ReviewFindingStatus.Dismissed, " záměr ", Now).ShouldBeTrue();

    finding.Status.ShouldBe(ReviewFindingStatus.Dismissed);
    finding.ResolutionNote.ShouldBe("záměr");
    finding.StatusChangedAtUtc.ShouldBe(Now);
    review.OpenFindingsCount.ShouldBe(0);
  }

  [Fact]
  public void ChangeFindingStatus_ZnovuOtevreni_SmazePoznamku()
  {
    var review = NewReview();
    var finding = review.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Warning, "x");
    review.ChangeFindingStatus(finding.Id, ReviewFindingStatus.Resolved, "opraveno", Now);

    review.ChangeFindingStatus(finding.Id, ReviewFindingStatus.Open, "ignorováno", Now);

    finding.Status.ShouldBe(ReviewFindingStatus.Open);
    finding.ResolutionNote.ShouldBeNull();
  }

  [Fact]
  public void ChangeFindingStatus_NeznamyNalez_VratiFalse()
    => NewReview().ChangeFindingStatus(Guid.NewGuid(), ReviewFindingStatus.Resolved, null, Now).ShouldBeFalse();

  [Fact]
  public void MatchKey_IgnorujeVelikostPismenAMezery()
    => DeploymentReviewFinding.BuildMatchKey("D2a", " Employee", "Name ")
      .ShouldBe(DeploymentReviewFinding.BuildMatchKey("d2A", "employee", "NAME"));

  [Fact]
  public void CarryOverDismissedFrom_PrevezmeZamitnuteNalezy()
  {
    var previous = NewReview(1);
    var dismissed = previous.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Warning, "x").SetModel("Employee", null).SetFieldName("Labour");
    previous.ChangeFindingStatus(dismissed.Id, ReviewFindingStatus.Dismissed, "ustálený tvar", Now);
    var resolved = previous.AddFinding(Guid.Empty, "A1", ReviewFindingSeverity.Error, "y").SetModel("Employee", null);
    previous.ChangeFindingStatus(resolved.Id, ReviewFindingStatus.Resolved, null, Now);

    var current = NewReview(2);
    var again = current.AddFinding(Guid.Empty, "d2", ReviewFindingSeverity.Warning, "x2").SetModel("EMPLOYEE", null).SetFieldName("labour");
    var reappeared = current.AddFinding(Guid.Empty, "A1", ReviewFindingSeverity.Error, "y2").SetModel("Employee", null);
    var fresh = current.AddFinding(Guid.Empty, "B1", ReviewFindingSeverity.Error, "z");

    current.CarryOverDismissedFrom(previous, Now).ShouldBe(1);

    again.Status.ShouldBe(ReviewFindingStatus.Dismissed);
    again.ResolutionNote.ShouldBe("Zamítnuto v kole 1: ustálený tvar");
    reappeared.Status.ShouldBe(ReviewFindingStatus.Open);
    fresh.Status.ShouldBe(ReviewFindingStatus.Open);
  }

  [Fact]
  public void ResolveFindingsAbsentIn_VyresiJenChybejiciOtevreneNalezy()
  {
    var previous = NewReview(1);
    var fixedOne = previous.AddFinding(Guid.Empty, "D2", ReviewFindingSeverity.Error, "x").SetModel("Employee", null);
    var stillThere = previous.AddFinding(Guid.Empty, "A1", ReviewFindingSeverity.Error, "y").SetModel("Employee", null);
    var dismissed = previous.AddFinding(Guid.Empty, "C1", ReviewFindingSeverity.Warning, "z");
    previous.ChangeFindingStatus(dismissed.Id, ReviewFindingStatus.Dismissed, "záměr", Now);

    var current = NewReview(2);
    current.AddFinding(Guid.Empty, "a1", ReviewFindingSeverity.Error, "y").SetModel("employee", null);

    previous.ResolveFindingsAbsentIn(current, Now).ShouldBe(1);

    fixedOne.Status.ShouldBe(ReviewFindingStatus.Resolved);
    fixedOne.ResolutionNote.ShouldBe("Automaticky vyřešeno – v kole 2 se už nevyskytuje.");
    stillThere.Status.ShouldBe(ReviewFindingStatus.Open);
    dismissed.Status.ShouldBe(ReviewFindingStatus.Dismissed);
  }
}
