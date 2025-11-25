using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LetterFrequency.Client.Components.Pages
{
    partial class LetterAnalyzer : ComponentBase
    {
        private string UserText { get; set; } = string.Empty;
        private Dictionary<string, int>? Results;
        private bool IsBusy = false;

        [Inject] public IJSRuntime JSRuntime { get; set; } = default!;
        private async Task Analyze()
        {
            IsBusy = true;
            Results = null;

            try
            {
                Results = await ApiClient.AnalyzeTextAsync(UserText);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                await JSRuntime.InvokeVoidAsync("alert", "Error analyzing text: " + ex.Message);
            }
            finally
            {
                IsBusy = false;
                StateHasChanged();
            }
        }


    }
}
