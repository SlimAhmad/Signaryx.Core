// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Coordinations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Managements.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.UberManagements.Samples
{
    internal class ValidUberManagementService
    {
        public ValidUberManagementService(IFirstManagementService firstManagementService, ISecondManagementService secondManagementService) { }
    }

    internal class SkippingUberManagementService
    {
        public SkippingUberManagementService(IFirstCoordinationService firstCoordinationService, ISecondCoordinationService secondCoordinationService) { }
    }
}
