using System.ComponentModel.DataAnnotations;

using LeoHR.Server.Shared.Models.Filter;

namespace LeoHR.Server.Features.OnboardingFlows.Dto;

/// <remarks><c>Today</c> is the caller's local date; the server's clock may be on another day.</remarks>
public record StartingSoonFilterModel([Required] DateOnly? Today = null) : BaseFilterModel;
