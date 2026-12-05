

namespace Souqify.Application.Helpers
{
    public static class DiscountHelper
    {
        public static int? DiscountPercent(decimal compareAtPrice,decimal basePrice)
        {
            if(basePrice<=0) 
                return null;

            if (compareAtPrice <= basePrice)
                return null;

            var percent = (compareAtPrice - basePrice) / compareAtPrice * 100;

            // Round down, so the badge never shows more than the real discount (5.7% shows as 5%)
            var roundedPercentage=(int) Math.Floor(percent);

            return roundedPercentage >= 1 ? roundedPercentage : null;
        }
    }
}
