// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Samples.Blazor.Models.Messages;
using Signaryx.Samples.Blazor.Services.Views.MessageViews;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class MessagesComponent : ViewComponentBase
    {
        private List<Message> messages = [];

        [Inject]
        public IMessageViewService MessageViewService { get; set; }

        /// <summary>Whose messages to show, or null for everyone's.</summary>
        [Parameter]
        public string Email { get; set; }

        protected override async Task OnParametersSetAsync() =>
            this.messages = await MessageViewService.RetrieveMessagesAsync(Email);
    }
}
