using AVAIntegrationModeler.Contracts.DeploymentReviews;
using AVAIntegrationModeler.Web.SyncfusionApp.Components.Widgets;
using AVAIntegrationModeler.Web.SyncfusionApp.Mapping;
using AVAIntegrationModeler.Web.SyncfusionApp.ViewModels;
using AVAIntegrationModeler.Contracts.DTO;
using Shouldly;
using Xunit;

namespace AVAIntegrationModeler.Web.SyncfusionApp.Test.ViewModels;

/// <summary>
/// Unit testy pro zobrazení zhodnocení nasazení v UI.
/// </summary>
public class DeploymentReviewDisplayTests
{
  [Theory]
  [InlineData(null, null, null, "Nezhodnoceno")]
  [InlineData(ReviewVerdict.Approved, 0, 2, "Schváleno (kolo 2)")]
  [InlineData(ReviewVerdict.ChangesRequested, 1, 1, "K opravě · 1 otevřený (kolo 1)")]
  [InlineData(ReviewVerdict.ChangesRequested, 3, 2, "K opravě · 3 otevřené (kolo 2)")]
  [InlineData(ReviewVerdict.ChangesRequested, 7, 3, "K opravě · 7 otevřených (kolo 3)")]
  public void SummaryText_VratiSouhrn(ReviewVerdict? verdict, int? open, int? round, string expected)
    => DeploymentReviewDisplay.SummaryText(verdict, open, round).ShouldBe(expected);

  [Fact]
  public void VerdictBadgeCss_RozlisiVerdikty()
  {
    DeploymentReviewDisplay.VerdictBadgeCss(ReviewVerdict.Approved).ShouldBe("bg-success");
    DeploymentReviewDisplay.VerdictBadgeCss(ReviewVerdict.ChangesRequested).ShouldBe("bg-danger");
    DeploymentReviewDisplay.VerdictBadgeCss(null).ShouldBe("bg-secondary");
  }

  [Fact]
  public void Texty_PokryvajiVsechnyHodnotyEnumu()
  {
    foreach (var s in Enum.GetValues<ReviewFindingSeverity>())
      DeploymentReviewDisplay.SeverityText(s).ShouldNotBeNullOrWhiteSpace();
    foreach (var s in Enum.GetValues<ReviewFindingStatus>())
      DeploymentReviewDisplay.StatusText(s).ShouldNotBe(s.ToString());
    foreach (var v in Enum.GetValues<ReviewVerdict>())
      DeploymentReviewDisplay.VerdictText(v).ShouldNotBe(v.ToString());
  }

  [Fact]
  public void DeploymentMapper_PrevezmeSouhrnZhodnoceni()
  {
    var vm = DeploymentMapper.MapToDeploymentListViewModel(new DeploymentDTO
    {
      Id = Guid.NewGuid(),
      Code = "DEP",
      LatestReviewVerdict = ReviewVerdict.ChangesRequested,
      LatestReviewOpenFindings = 2,
      LatestReviewRound = 1
    })!;

    vm.ReviewText.ShouldBe("K opravě · 2 otevřené (kolo 1)");
  }

  [Theory]
  [InlineData(AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus.HandedOver, "Předáno ke kontrole – čeká na: programátor")]
  [InlineData(AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus.ChangesRequested, "K opravě – čeká na: analytik")]
  [InlineData(AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus.WithArchitect, "U architekta – čeká na: architekt")]
  [InlineData(AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus.Deployed, "Nasazeno")]
  public void StatusWithRoleText_VratiStavARoli(AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus status, string expected)
    => DeploymentStatusDisplay.StatusWithRoleText(status).ShouldBe(expected);

  [Fact]
  public void StatusDisplay_PokryvaVsechnyStavyVPoradi()
  {
    DeploymentStatusDisplay.Ordered.ShouldBe(Enum.GetValues<AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus>(), ignoreOrder: true);
    foreach (var s in Enum.GetValues<AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus>())
      DeploymentStatusDisplay.StatusText(s).ShouldNotBe(s.ToString());
  }

  [Fact]
  public void DeploymentMapper_PrevezmeStav()
  {
    var vm = DeploymentMapper.MapToDeploymentListViewModel(new DeploymentDTO
    {
      Id = Guid.NewGuid(),
      Code = "DEP",
      Status = AVAIntegrationModeler.Contracts.Deployments.DeploymentStatus.DocumentationReview
    })!;

    vm.StatusText.ShouldBe("Dokumentace ke schválení");
    vm.WaitingOn.ShouldBe("analytik");
  }

  private static readonly List<DeploymentReviewFindingDTO> Findings =
  [
    new() { Id = Guid.NewGuid(), RuleCode = "E1", Severity = ReviewFindingSeverity.Error, Status = ReviewFindingStatus.Open, Message = "a" },
    new() { Id = Guid.NewGuid(), RuleCode = "W1", Severity = ReviewFindingSeverity.Warning, Status = ReviewFindingStatus.Dismissed, Message = "b" },
    new() { Id = Guid.NewGuid(), RuleCode = "E2", Severity = ReviewFindingSeverity.Error, Status = ReviewFindingStatus.Resolved, Message = "c" },
    new() { Id = Guid.NewGuid(), RuleCode = "W2", Severity = ReviewFindingSeverity.Warning, Status = ReviewFindingStatus.Open, Message = "d" }
  ];

  [Theory]
  [InlineData("open", "all", "E1,W2")]
  [InlineData("all", "all", "E1,W1,E2,W2")]
  [InlineData("Dismissed", "all", "W1")]
  [InlineData("all", "Error", "E1,E2")]
  [InlineData("open", "Warning", "W2")]
  public void FilterFindings_FiltrujePodleStavuAZavaznosti(string status, string severity, string expected)
    => string.Join(",", DeploymentReviewPanel.FilterFindings(Findings, status, severity).Select(f => f.RuleCode)).ShouldBe(expected);

  [Fact]
  public void ReplaceFinding_NahradiJenDanyNalez()
  {
    var review = new DeploymentReviewDTO { Id = Guid.NewGuid(), Findings = Findings.ToList() };
    var updated = Findings[0] with { Status = ReviewFindingStatus.Resolved };

    var result = DeploymentReviewPanel.ReplaceFinding(review, updated);

    result.Findings[0].Status.ShouldBe(ReviewFindingStatus.Resolved);
    result.Findings.Skip(1).ShouldBe(Findings.Skip(1));
    review.Findings[0].Status.ShouldBe(ReviewFindingStatus.Open);
  }
}
