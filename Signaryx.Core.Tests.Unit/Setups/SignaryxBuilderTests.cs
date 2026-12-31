// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------
using System;
using System.IO;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Signaryx.Abstractions.Files;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Abstractions.Storages;
using Signaryx.Core.Clients;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.FileSystem;
using Signaryx.Pdf;

namespace Signaryx.Core.Tests.Unit.Setups
{
    public class SignaryxBuilderTests
    {
        [Fact]
        public void ShouldAskForDatabaseIfNoneIsChosen()
        {
            // given
            var services = new ServiceCollection();
            services.AddSignaryx().UseFileSystem(rootPath: Path.GetTempPath());
            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // when
            Action getClientAction = () => serviceProvider.GetRequiredService<ISignaryxClient>();

            // then
            getClientAction.Should().Throw<InvalidOperationException>().WithMessage("*UseSqlServer or UsePostgreSql*");
        }

        [Fact]
        public void ShouldAskForFileStorageIfNoneIsChosen()
        {
            // given
            var services = new ServiceCollection();
            services.AddSignaryx().UseStorage(Mock.Of<IStorageBrokerProvider>());
            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // when
            Action getClientAction = () => serviceProvider.GetRequiredService<ISignaryxClient>();

            // then
            getClientAction.Should().Throw<InvalidOperationException>().WithMessage("*UseFileSystem or UseAzureBlobs*");
        }

        [Fact]
        public void ShouldFindMissingChoiceWhenApplicationStarts()
        {
            // given
            var services = new ServiceCollection();
            services.AddSignaryx();
            using ServiceProvider serviceProvider = services.BuildServiceProvider();
            IHostedService hostedService = serviceProvider.GetRequiredService<IHostedService>();

            // when
            Action startAction = () => hostedService.StartAsync(TestContext.Current.CancellationToken);

            // then
            startAction.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void ShouldRegisterEveryChoice()
        {
            // given
            var services = new ServiceCollection();

            var docuSealAccount = new DocuSealAccount
            {
                ApiKey = "key",
                ApiAddress = "https://api.docuseal.com"
            };

            // when
            services.AddSignaryx()
                .UseFileSystem(rootPath: Path.GetTempPath())
                .AddDocuSeal(docuSealAccount)
                .UseSigningCodeSender<SampleSender>()
                .UseSigningReminderSender<SampleSender>();

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // then
            serviceProvider.GetService<IPdfEngine>().Should().BeOfType<PdfEngine>();
            serviceProvider.GetService<IFileStorageProvider>().Should().BeOfType<FileSystemStorageProvider>();
            serviceProvider.GetService<ISigningProvider>().Should().BeOfType<DocuSealProvider>();
            serviceProvider.GetService<ISigningCodeSender>().Should().BeOfType<SampleSender>();
            serviceProvider.GetService<ISigningReminderSender>().Should().BeOfType<SampleSender>();
        }

        [Fact]
        public void ShouldKeepLastChoiceAndAddSignaryxOnce()
        {
            // given
            var services = new ServiceCollection();
            IPdfEngine firstPdfEngine = Mock.Of<IPdfEngine>();
            IPdfEngine lastPdfEngine = Mock.Of<IPdfEngine>();

            // when
            services.AddSignaryx().UsePdfEngine(firstPdfEngine);
            services.AddSignaryx().UsePdfEngine(lastPdfEngine);
            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // then
            serviceProvider.GetServices<IPdfEngine>().Should().ContainSingle().Which.Should().BeSameAs(lastPdfEngine);
            serviceProvider.GetServices<IHostedService>().Should().ContainSingle();
        }

        [Fact]
        public void ShouldKeepClientOfTheApplication()
        {
            // given
            var services = new ServiceCollection();
            ISignaryxClient ownClient = Mock.Of<ISignaryxClient>();
            services.AddSingleton(ownClient);

            // when
            services.AddSignaryx();
            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // then
            serviceProvider.GetRequiredService<ISignaryxClient>().Should().BeSameAs(ownClient);
        }
    }
}
