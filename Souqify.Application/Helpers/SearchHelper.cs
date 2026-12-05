

namespace Souqify.Application.Helpers
{
    public static class SearchHelper
    {
        public static List<string> GetSearchTerms(string? searchText)
        {
            if (string.IsNullOrEmpty(searchText)) return new List<string>();

            var words= searchText.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            List<string> cleanWords = new List<string>();

            foreach(var word in words)
            {
                string cleanWord = "";

                foreach(var character in word.ToLowerInvariant())
                {
                    if (char.IsLetterOrDigit(character))
                        cleanWord += character;
                }

                if(cleanWord.Length > 0) 
                    cleanWords.Add(cleanWord);
            }

            return cleanWords;
        }
    }
}
