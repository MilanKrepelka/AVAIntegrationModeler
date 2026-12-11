using AVAIntegrationModeler.Contracts.Deployments;
using AVAIntegrationModeler.Domain.DeploymentAggregate;
using Shouldly;

namespace AVAIntegrationModeler.Domain.Test.DeploymentAggregate;

/// <summary>
/// Unit testy stavu nasazení (Deployment.ChangeStatus).
/// </summary>
public class DeploymentStatusTests
{
  private static readonly DateTime Now = new(2026, 12, 11, 12, 0, 0, DateTimeKind.Utc);

  [Fact]
  public void NoveNasazeni_JeVeStavuPredanoKeKontrole()
  {
    var d = new Deployment(Guid.NewGuid(), "DEP");
    d.Status.ShouldBe(DeploymentStatus.HandedOver);
    d.StatusChangedAtUtc.ShouldBeNull();
  }

  [Fact]
  public void ChangeStatus_ZmeniStavAVratiZaznam()
  {
    var d = new Deployment(Guid.NewGuid(), "DEP");

    var change = d.ChangeStatus(DeploymentStatus.ChangesRequested, Now, " Claude ", " kolo 1 ", isAutomatic: true);

    change.ShouldNotBeNull();
    change.DeploymentId.ShouldBe(d.Id);
    change.FromStatus.ShouldBe(DeploymentStatus.HandedOver);
    change.ToStatus.ShouldBe(DeploymentStatus.ChangesRequested);
    change.ChangedAtUtc.ShouldBe(Now);
    change.ChangedBy.ShouldBe("Claude");
    change.Note.ShouldBe("kolo 1");
    change.IsAutomatic.ShouldBeTrue();
    d.Status.ShouldBe(DeploymentStatus.ChangesRequested);
    d.StatusChangedAtUtc.ShouldBe(Now);
  }

  [Theory]
  [InlineData(DeploymentStatus.HandedOver, DeploymentStatus.Deployed)]
  [InlineData(DeploymentStatus.Deployed, DeploymentStatus.HandedOver)]
  [InlineData(DeploymentStatus.Cancelled, DeploymentStatus.WithArchitect)]
  public void ChangeStatus_RucneZLibovolnehoDoLibovolneho(DeploymentStatus from, DeploymentStatus to)
  {
    var d = new Deployment(Guid.NewGuid(), "DEP");
    d.ChangeStatus(from, Now, "x", null, false);

    d.ChangeStatus(to, Now.AddMinutes(1), "x", null, false).ShouldNotBeNull();
    d.Status.ShouldBe(to);
  }

  [Fact]
  public void ChangeStatus_StejnyStav_VratiNullANemeni()
  {
    var d = new Deployment(Guid.NewGuid(), "DEP");
    d.ChangeStatus(DeploymentStatus.HandedOver, Now, "x", null, false).ShouldBeNull();
    d.StatusChangedAtUtc.ShouldBeNull();
  }

  [Fact]
  public void ChangeStatus_BezAutoraAPoznamky_DoplniModelerANull()
  {
    var change = new Deployment(Guid.NewGuid(), "DEP").ChangeStatus(DeploymentStatus.Deployed, Now, " ", " ", false)!;
    change.ChangedBy.ShouldBe("Modeler");
    change.Note.ShouldBeNull();
  }

  [Fact]
  public void ChangeStatus_NeplatnyStav_VyhodiVyjimku()
    => Should.Throw<ArgumentException>(() => new Deployment(Guid.NewGuid(), "DEP").ChangeStatus((DeploymentStatus)99, Now, "x", null, false));
}
