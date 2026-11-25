using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.IdentityModel.Tokens;
using Souqify.Application.Exceptions;
using Souqify.Application.Models;
using System.Globalization;

namespace Souqify.Helpers
{
    public static class SpecFilterParser
    {
        public static List<SpecFilter> FileStyleUriParser(IQueryCollection keyValuePairs )
        {
            List<SpecFilter> specFilters = new List<SpecFilter>();

            foreach(var (key,value) in keyValuePairs)
            {
                SpecFilter specFilter = new SpecFilter();

                //filter only the specs
                if (!key.StartsWith("spec.", StringComparison.OrdinalIgnoreCase))
                    continue;


                var urlParts = key.Split('.');

                if (urlParts.Length < 2 || urlParts.Length > 3 || urlParts[1] == "")
                    throw new BadRequestException($"'{key}' is not a valid spec filter. Use spec.key, spec.key.min or spec.key.max.");

                var questionKey = urlParts[1].ToLowerInvariant();

                string filterKind = "";

                if (urlParts.Length == 3)
                {
                    filterKind = urlParts[2].ToLowerInvariant(); // min or max
                }

                specFilter = specFilters.FirstOrDefault(sp => sp.Key == questionKey);

                if( specFilter == null )
                {
                    specFilter=new SpecFilter();
                    specFilter.Key = questionKey;

                    specFilters.Add( specFilter );
                }

                if (filterKind.IsNullOrEmpty())
                {
                    specFilter.Values = value.ToString().Split(',').ToList();
                }else if (filterKind == "min")
                {
                    var isDecimal = decimal.TryParse(value.ToString(),NumberStyles.Number,CultureInfo.InvariantCulture,out var number);

                    if (isDecimal == false)
                    {
                        throw new BadRequestException($"'{value}' is not a number for '{key}'.");
                    }
                    else
                    {
                        specFilter.Min = number;
                    }

                }else if (filterKind == "max")
                {
                    var isDecimal = decimal.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var number);

                    if (isDecimal == false)
                    {
                        throw new BadRequestException($"'{value}' is not a number for '{key}'.");
                    }
                    else
                    {
                        specFilter.Max = number;
                    }
                }
            }

            return specFilters;
        }
    }
}
