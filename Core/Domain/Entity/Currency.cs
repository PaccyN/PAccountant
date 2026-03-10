using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Domain;

public record Currency(
    [property: StringLength(10)] string Id, 
    [property: StringLength(10)] string Code, 
    [property: Column(TypeName = "decimal(18,6)")] decimal RateToBase = 1m);
