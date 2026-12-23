using Xunit; using RealAndNatural.Application;
public class PricingTests { [Fact] public void CalculatesTotal()=>Assert.Equal(440m,Pricing.LineTotal(220m,2)); [Fact] public void RejectsInvalidQuantity()=>Assert.Throws<ArgumentOutOfRangeException>(()=>Pricing.LineTotal(220m,0)); }
