// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Xeptions;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>Shows what a component is doing and what went wrong, the same way in each one.</summary>
    public abstract class ViewComponentBase : ComponentBase
    {
        protected bool IsBusy { get; private set; }
        protected List<string> Errors { get; private set; } = [];

        protected async Task RunAsync(Func<ValueTask> action)
        {
            IsBusy = true;
            Errors = [];
            StateHasChanged();

            try
            {
                await action();
            }
            catch (Xeption exception)
            {
                Errors = MapToErrors(exception);
            }
            finally
            {
                IsBusy = false;
            }
        }

        protected void ShowError(string error) =>
            Errors = [error];

        private static List<string> MapToErrors(Xeption exception)
        {
            List<string> details = (exception.InnerException?.Data ?? new Hashtable())
                .Cast<DictionaryEntry>()
                    .Where(entry => entry.Value is List<string>)
                        .Select(entry => $"{entry.Key}: {string.Join(", ", (List<string>)entry.Value)}")
                            .ToList();

            return details.Count > 0
                ? details
                : [exception.InnerException?.Message ?? exception.Message];
        }
    }
}
