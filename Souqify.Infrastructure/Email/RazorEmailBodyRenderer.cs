

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using Souqify.Application.Interfaces;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.Email
{
    public class RazorEmailBodyRenderer : IEmailBodyRenderer
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILoggerFactory _loggerFactory;

        public RazorEmailBodyRenderer(IServiceProvider serviceProvider, ILoggerFactory loggerFactory)
        {
            _serviceProvider = serviceProvider;
            _loggerFactory = loggerFactory;
        }

        public async Task<string> OrderConfirmationAsync(Order order, string firstName)
        {
            await using var htmlRenderer = new HtmlRenderer(_serviceProvider, _loggerFactory);

            var html = await htmlRenderer.Dispatcher.InvokeAsync(async () =>
            {
                var dictionary = new Dictionary<string, object?>
                {
                    {nameof(OrderConfirmationEmail.FirstName), firstName },
                    {nameof(OrderConfirmationEmail.Order),order }
                };
                var parametars = ParameterView.FromDictionary(dictionary);
                var output = await htmlRenderer.RenderComponentAsync<OrderConfirmationEmail>(parametars);

                return output.ToHtmlString();
            });

            return html;
        }

        public async Task<string> ResetPasswordAsync(string firstName,string link,int time)
        {
            await using var htmlrenderer=new HtmlRenderer(_serviceProvider, _loggerFactory);

            var html = await htmlrenderer.Dispatcher.InvokeAsync(async () =>
            {
                var dictionary = new Dictionary<string, object?>
                {
                    { nameof(ForgetPasswordEmail.FirstName),firstName },
                    {nameof(ForgetPasswordEmail.Link),link },
                    {nameof(ForgetPasswordEmail.Time),time }
                };

                var parameters = ParameterView.FromDictionary(dictionary);
                var output = await htmlrenderer.RenderComponentAsync<ForgetPasswordEmail>(parameters);

                return output.ToHtmlString();
            });

            return html;
        }
    }
}
