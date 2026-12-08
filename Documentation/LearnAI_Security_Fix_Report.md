# LearnAI Security Fix Report

## Vulnerabilities addressed

### N1 — Semantic memory user isolation (High)

- **Root cause:** Semantic memory records were stored in a shared vector collection without owner metadata; search and mutation operations had no ownership checks.
- **Implementation:** `MemoryRecord` persists `OwnerId`. `KernelMemoryService` now requires an owner for save/search/update/delete, applies owner filtering during vector search, and verifies record ownership before update or deletion. The API validates the owner identifier and returns not-found for records that are missing or owned by another user. The Web controller does not accept an owner ID from browser DTOs; it derives a canonical GUID from the authenticated `NameIdentifier` claim and forwards it over the existing internal API-key-protected channel. Missing or invalid Web identity is rejected.
- **Regression coverage:** Tests verify owner persistence, search isolation, inability to update/delete another user's record, successful owner operations, and API rejection of missing or invalid owner identity.

### N2 — RAG PDF upload resource protection (Medium)

- **Root cause:** Upload processing lacked configured file, page-count, and extracted-text limits and did not provide request throttling or end-to-end cancellation.
- **Implementation:** `RagUploadOptions` configures upload/request body size, page and extracted-text limits, and fixed-window rate-limit parameters. Startup validates the configuration; multipart and request-body limits enforce the request ceiling. RAG upload and query actions use the configured rate-limit policy. PDF extraction checks the page cap before extraction, appends words incrementally under the text cap, checks cancellation between pages and words, and normalizes malformed input to `InvalidDataException`. The controller returns 413 for configured size/page/text violations, 400 for invalid/unsupported PDFs, propagates cancellation, and passes the token through extraction, ingestion, chunking, and embedding operations.
- **Regression coverage:** Tests cover file size, page count, extracted text, malformed PDFs, pre-cancelled extraction/request handling, valid upload and cancellation propagation, and rate-limit policy attachment to both expensive endpoints.

## Files changed for N1/N2

- `LearnAI.Kernel/Services/KernelMemoryService.cs`
- `LearnAI.API/Controllers/KernelController.cs`
- `LearnAI.Web/Controllers/KernelController.cs`
- `LearnAI.API/Controllers/RagController.cs`
- `LearnAI.API/Options/RagUploadOptions.cs`
- `LearnAI.API/Program.cs`
- `LearnAI.API/appsettings.json`
- `LearnAI.RAG/Services/PdfExtractorService.cs`
- `LearnAI.RAG/Services/PdfExtractionLimitExceededException.cs`
- `LearnAI.RAG/Services/TextChunkerService.cs`
- `LearnAI.RAG/Services/RagOrchestrator.cs`
- `LearnAI.AITests/LearnAI.AITests.csproj`
- `LearnAI.AITests/KernelServices/KernelMemoryService_Tests.cs`
- `LearnAI.AITests/KernelServices/KernelMemoryController_Tests.cs`
- `LearnAI.AITests/RAGServices/PdfExtractorService_Tests.cs`
- `LearnAI.AITests/RAGServices/RagController_Tests.cs`
- `Documentation/LearnAI_Security_Fix_Report.md`

## Verification

- **Build:** Complete solution build succeeded after the changes.
- **Automated tests:** `LearnAI.AITests` ran 76 tests: 75 passed, 1 failed. All new semantic-memory and PDF/RAG regression tests passed.
- **Remaining test failure:** `LearnAI.AITests.ToolsServices.ToolExecutionEngine_Tests.ApplySelectionPolicy_ShouldMapRequiredStrategyCorrectlyWhenRegistered` fails at line 91 because the test's reflection lookup for a `type` property on `options.ToolChoice` returns null. This test and its production code are outside the N1/N2 changes. The test fails when run alone as well. A clean pre-change baseline was unavailable in the already-dirty workspace, so it is reported as unrelated to these fixes, not proven pre-existing.
- **Cross-user isolation:** Verified by in-memory vector-store tests for owner-filtered search and rejected cross-owner update/delete; API tests verify missing/invalid owner rejection.
- **PDF limits and cancellation:** Verified by unit tests for size, page, text, invalid-file, cancellation, valid ingestion, and policy metadata. No live Kestrel request test was added for server-level body rejection or an actual 429 response.

## Remaining risks and limitations

- PDF parsing is synchronous inside PdfPig. `Task.Run` keeps the controller asynchronous, and the token is checked between pages and extracted words, but cancellation cannot interrupt PdfPig during document opening or a single parsing operation.
- Rate-limit partitioning uses the user ID forwarded by the trusted Web application (falling back to remote IP when absent). API endpoints depend on the configured internal API key remaining secret; compromise of that key would allow callers to reach internal endpoints and supply their own owner/user identifier.
- The API receives owner/user IDs as internal request parameters; the browser-facing Web memory actions intentionally derive memory ownership from the authenticated claim rather than accepting an owner value from the client.
- Runtime verification did not include live HTTP integration tests for Kestrel request-body limits or rate-limit exhaustion. Those should be added if the repository adopts an API integration-test host.

## Findings not addressed

- The unrelated `ToolExecutionEngine` test failure described above is outside the requested N1/N2 scope and was not changed.
- Live-host tests for Kestrel body-size rejection and actual 429 responses remain future verification work.
