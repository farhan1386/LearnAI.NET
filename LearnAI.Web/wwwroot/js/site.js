(function () {
    "use strict";

    const CONFIG = {
        apiEndpoint: "/Chat/Send",
        storageKey: "learnai_chat_sessions_v1",
        maxInputHeight: 160
    };

    let isStreaming = false;
    let abortController = null;
    let currentSessionId = null;
    let activePopupCheckbox = null;
    let sessions = loadSessions();

    const dom = {
        viewport: document.querySelector(".ai-chat-viewport"),
        feed: document.querySelector(".ai-chat-feed"),
        emptyState: document.querySelector(".ai-empty-state"),
        input: document.querySelector(".ai-composer-input"),
        submitBtn: document.querySelector(".ai-composer-submit"),
        newChatBtn: document.querySelector(".ai-btn-new"),
        modelSelect: document.querySelector(".ai-model-select"),
        systemPrompt: document.getElementById("systemPromptInput"),
        temperature: document.getElementById("temperatureInput"),
        maxTokens: document.getElementById("maxTokensInput"),
        promptCards: document.querySelectorAll(".ai-prompt-card")
    };

    document.addEventListener("DOMContentLoaded", () => {
        bindChatEvents();
        initRagWorkspace();
        initCurriculumChecklist();
        initDashboardProgress();
        autoResizeInput();
        if (dom.input) dom.input.focus();
    });

    function bindChatEvents() {
        if (dom.input) {
            dom.input.addEventListener("input", autoResizeInput);
            dom.input.addEventListener("keydown", (e) => {
                if (e.key === "Enter" && !e.shiftKey) {
                    e.preventDefault();
                    if (!isStreaming) handleSendMessage();
                }
            });
        }

        if (dom.submitBtn) {
            dom.submitBtn.addEventListener("click", (e) => {
                e.preventDefault();
                if (isStreaming) {
                    stopGeneration();
                } else {
                    handleSendMessage();
                }
            });
        }

        if (dom.newChatBtn) {
            dom.newChatBtn.addEventListener("click", (e) => {
                e.preventDefault();
                startNewChat();
            });
        }

        dom.promptCards.forEach((card) => {
            if (card.hasAttribute("onclick")) return;
            card.addEventListener("click", () => {
                const textEl = card.querySelector(".ai-card-text");
                const promptText = textEl ? textEl.textContent.trim() : card.textContent.trim();
                if (dom.input && promptText && !isStreaming) {
                    dom.input.value = promptText;
                    autoResizeInput();
                    handleSendMessage();
                }
            });
        });

        document.addEventListener("click", async (e) => {
            const copyBtn = e.target.closest(".btn-copy-code");
            if (!copyBtn) return;

            const wrapper = copyBtn.closest(".code-block-wrapper");
            const codeEl = wrapper?.querySelector("pre code") || wrapper?.querySelector("pre");
            if (!codeEl) return;

            try {
                await navigator.clipboard.writeText(codeEl.innerText);
                const prevText = copyBtn.textContent;
                copyBtn.textContent = "Copied!";
                copyBtn.style.borderColor = "#10b981";
                copyBtn.style.color = "#10b981";
                setTimeout(() => {
                    copyBtn.textContent = prevText;
                    copyBtn.style.borderColor = "";
                    copyBtn.style.color = "";
                }, 1800);
            } catch (err) {
                console.error("Clipboard copy failed:", err);
            }
        });

        document.addEventListener("keydown", (e) => {
            if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k") {
                e.preventDefault();
                startNewChat();
            }
        });
    }

    async function handleSendMessage() {
        if (!dom.input || isStreaming) return;

        const message = dom.input.value.trim();
        if (!message) return;

        if (!currentSessionId) {
            currentSessionId = createSession(message);
        }

        dom.input.value = "";
        autoResizeInput();

        appendUserMessage(message);
        saveMessageToSession(currentSessionId, "user", message);

        const aiBody = appendAiPlaceholder();
        const selectedModel = dom.modelSelect ? dom.modelSelect.value : "phi4";
        const systemPrompt = dom.systemPrompt ? dom.systemPrompt.value.trim() : "";
        const temperature = dom.temperature ? parseFloat(dom.temperature.value) : 0.7;
        const maxTokens = dom.maxTokens ? parseInt(dom.maxTokens.value, 10) : 1000;

        setStreamingState(true);
        abortController = new AbortController();

        let fullResponse = "";

        try {
            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const headers = { "Content-Type": "application/json" };
            if (tokenInput) {
                headers["RequestVerificationToken"] = tokenInput.value;
            }

            const response = await fetch(CONFIG.apiEndpoint, {
                method: "POST",
                headers,
                body: JSON.stringify({
                    sessionId: currentSessionId,
                    message: message,
                    model: selectedModel,
                    systemPrompt: systemPrompt,
                    temperature: temperature,
                    maxTokens: maxTokens,
                    history: getSessionHistory(currentSessionId)
                }),
                signal: abortController.signal
            });

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }

            const contentType = response.headers.get("content-type") || "";

            if (contentType.includes("text/event-stream") || contentType.includes("text/plain")) {
                const reader = response.body.getReader();
                const decoder = new TextDecoder();

                while (true) {
                    const { done, value } = await reader.read();
                    if (done) break;

                    const chunk = decoder.decode(value, { stream: true });

                    if (contentType.includes("text/event-stream")) {
                        const lines = chunk.split("\n");
                        for (const line of lines) {
                            if (line.startsWith("data: ")) {
                                const payload = line.slice(6);
                                if (payload === "[DONE]") continue;
                                try {
                                    const parsed = JSON.parse(payload);
                                    fullResponse += parsed.token || parsed.content || parsed.text || "";
                                } catch {
                                    fullResponse += payload;
                                }
                            }
                        }
                    } else {
                        fullResponse += chunk;
                    }

                    aiBody.innerHTML = renderMarkdown(fullResponse);
                    scrollToBottom();
                }
            } else {
                const data = await response.json();
                fullResponse = data.reply || data.response || data.message || data.content || "No response received.";
                aiBody.innerHTML = renderMarkdown(fullResponse);
                scrollToBottom(true);
            }

            if (fullResponse.trim()) {
                saveMessageToSession(currentSessionId, "assistant", fullResponse);
            }
        } catch (err) {
            if (err.name === "AbortError") {
                if (!fullResponse) {
                    aiBody.innerHTML = `<span class="text-muted"><em>Generation stopped.</em></span>`;
                } else {
                    saveMessageToSession(currentSessionId, "assistant", fullResponse);
                }
            } else {
                console.error("Chat Error:", err);
                aiBody.innerHTML = `
                    <div class="p-2 px-3 rounded-3 bg-danger-subtle text-danger border border-danger-subtle small">
                        <strong>Connection Error:</strong> Unable to reach the AI service (${escapeHtml(err.message)}).
                    </div>`;
            }
        } finally {
            setStreamingState(false);
            abortController = null;
            if (dom.input) dom.input.focus();
        }
    }
    function stopGeneration() {
        if (abortController) {
            abortController.abort();
        }
        setStreamingState(false);
    }

    function startNewChat() {
        if (isStreaming) stopGeneration();
        currentSessionId = null;

        if (dom.feed) {
            dom.feed.querySelectorAll(".msg-user-row, .msg-ai-row").forEach((el) => el.remove());
        }
        if (dom.emptyState) {
            dom.emptyState.style.display = "";
        }
        const titleEl = document.getElementById("activeSessionTitle");
        if (titleEl) titleEl.textContent = "Current Conversation";

        if (dom.input) {
            dom.input.value = "";
            autoResizeInput();
            dom.input.focus();
        }
    }

    function appendUserMessage(text) {
        if (!dom.feed) return;
        if (dom.emptyState) dom.emptyState.style.display = "none";

        const row = document.createElement("div");
        row.className = "msg-user-row";

        const bubble = document.createElement("div");
        bubble.className = "msg-user-bubble";
        bubble.textContent = text;

        row.appendChild(bubble);
        dom.feed.appendChild(row);
        scrollToBottom(true);
    }

    function appendAiPlaceholder() {
        if (!dom.feed) return null;

        const row = document.createElement("div");
        row.className = "msg-ai-row";
        row.innerHTML = `
            <div class="ai-badge">AI</div>
            <div class="markdown-body">
                <div class="typing-dots"><span></span><span></span><span></span></div>
            </div>
        `;
        dom.feed.appendChild(row);
        scrollToBottom(true);
        return row.querySelector(".markdown-body");
    }

    function setStreamingState(streaming) {
        isStreaming = streaming;
        if (!dom.submitBtn) return;

        if (streaming) {
            dom.submitBtn.classList.add("is-streaming");
            dom.submitBtn.setAttribute("title", "Stop generating");
            dom.submitBtn.innerHTML = `
                <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor">
                    <rect x="5" y="5" width="14" height="14" rx="2"></rect>
                </svg>`;
        } else {
            dom.submitBtn.classList.remove("is-streaming");
            dom.submitBtn.setAttribute("title", "Send message");
            dom.submitBtn.innerHTML = `
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                    <line x1="12" y1="19" x2="12" y2="5"></line>
                    <polyline points="5 12 12 5 19 12"></polyline>
                </svg>`;
        }
    }

    function autoResizeInput() {
        if (!dom.input) return;
        dom.input.style.height = "auto";
        dom.input.style.height = `${Math.min(dom.input.scrollHeight, CONFIG.maxInputHeight)}px`;
    }

    function scrollToBottom(force = false) {
        if (!dom.viewport) return;
        const threshold = 140;
        const isNearBottom =
            dom.viewport.scrollHeight - dom.viewport.scrollTop - dom.viewport.clientHeight < threshold;

        if (force || isNearBottom) {
            dom.viewport.scrollTop = dom.viewport.scrollHeight;
        }
    }

    function escapeHtml(str) {
        return String(str)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    function renderMarkdown(rawText) {
        if (!rawText) return "";

        const codeBlocks = [];
        let processed = rawText.replace(/```([a-zA-Z0-9_-]*)\n([\s\(\S\)]*?)```/g, (_, lang, code) => {
            const language = lang || "code";
            const index = codeBlocks.length;
            codeBlocks.push(`
                <div class="code-block-wrapper">
                    <div class="code-block-header">
                        <span>${escapeHtml(language)}</span>
                        <button type="button" class="btn-copy-code">Copy</button>
                    </div>
                    <pre><code>${escapeHtml(code.trimEnd())}</code></pre>
                </div>
            `);
            return `%%CODEBLOCK_${index}%%`;
        });

        processed = escapeHtml(processed);
        processed = processed.replace(/`([^`\n]+)`/g, "<code>$1</code>");
        processed = processed.replace(/\*\*([^*]+)\*\*/g, "<strong>$1</strong>");
        processed = processed.replace(/\*([^*\n]+)\*/g, "<em>$1</em>");
        processed = processed.replace(/^### (.+)$/gm, "<h5>$1</h5>");
        processed = processed.replace(/^## (.+)$/gm, "<h4>$1</h4>");
        processed = processed.replace(/^# (.+)$/gm, "<h3>$1</h3>");
        processed = processed.replace(/^\s*[-*]\s+(.+)$/gm, "<li>$1</li>");
        processed = processed.replace(/(<li>[\s\S]*?<\/li>)/g, "<ul>$1</ul>");
        processed = processed.replace(/<\/ul>\s*<ul>/g, "");
        processed = processed
            .split(/\n{2,}/)
            .map((block) => {
                const trimmed = block.trim();
                if (!trimmed) return "";
                if (trimmed.startsWith("%%CODEBLOCK_") || trimmed.startsWith("<h") || trimmed.startsWith("<ul")) {
                    return trimmed;
                }
                return `<p>${trimmed.replace(/\n/g, "<br>")}</p>`;
            })
            .join("");

        codeBlocks.forEach((html, idx) => {
            processed = processed.replace(`%%CODEBLOCK_${idx}%%`, html);
        });

        return processed;
    }

    function loadSessions() {
        try {
            return JSON.parse(localStorage.getItem(CONFIG.storageKey)) || {};
        } catch {
            return {};
        }
    }

    function persistSessions() {
        try {
            localStorage.setItem(CONFIG.storageKey, JSON.stringify(sessions));
        } catch (e) {
            console.warn("Could not save chat history to localStorage:", e);
        }
    }

    function createSession(firstMessage) {
        const id = "chat_" + Date.now();
        const title = firstMessage.slice(0, 42) + (firstMessage.length > 42 ? "..." : "");
        sessions[id] = {
            id,
            title,
            createdAt: new Date().toISOString(),
            messages: []
        };
        const titleEl = document.getElementById("activeSessionTitle");
        if (titleEl) titleEl.textContent = title;
        persistSessions();
        return id;
    }

    function saveMessageToSession(sessionId, role, content) {
        if (!sessions[sessionId]) return;
        sessions[sessionId].messages.push({
            role,
            content,
            timestamp: new Date().toISOString()
        });
        persistSessions();
    }

    function getSessionHistory(sessionId) {
        return sessions[sessionId]?.messages || [];
    }
    function initRagWorkspace() {
        const dropZone = document.getElementById("dropZone");
        const fileInput = document.getElementById("fileInput");
        const uploadStatus = document.getElementById("uploadStatus");
        const promptInput = document.getElementById("ragPromptInput");
        const sendBtn = document.getElementById("ragSendBtn");

        if (!dropZone || !fileInput) return;

        dropZone.addEventListener("click", () => fileInput.click());

        dropZone.addEventListener("dragover", (e) => {
            e.preventDefault();
            dropZone.classList.add("dragover");
        });

        dropZone.addEventListener("dragleave", () => dropZone.classList.remove("dragover"));

        dropZone.addEventListener("drop", (e) => {
            e.preventDefault();
            dropZone.classList.remove("dragover");
            if (e.dataTransfer.files.length) {
                fileInput.files = e.dataTransfer.files;
                processFileUpload();
            }
        });

        fileInput.addEventListener("change", () => {
            if (fileInput.files.length) processFileUpload();
        });

        async function processFileUpload() {
            const file = fileInput.files[0];
            if (!file) return;

            const formData = new FormData();
            formData.append("file", file);

            if (uploadStatus) {
                uploadStatus.className = "mt-3 p-2 px-3 rounded-3 bg-primary-subtle text-primary small fw-semibold text-center";
                uploadStatus.innerText = "Vectorizing document chunks...";
            }

            try {
                const response = await fetch("/Rag/UploadPdf", {
                    method: "POST",
                    body: formData
                });
                const data = await response.json();

                if (data.success) {
                    if (uploadStatus) {
                        uploadStatus.className = "mt-3 p-2 px-3 rounded-3 bg-success-subtle text-success small fw-semibold text-center";
                        uploadStatus.innerText = data.message;
                    }
                    if (promptInput) promptInput.disabled = false;
                    if (sendBtn) sendBtn.disabled = false;
                    if (promptInput) promptInput.focus();
                } else if (uploadStatus) {
                    uploadStatus.className = "mt-3 p-2 px-3 rounded-3 bg-danger-subtle text-danger small fw-semibold text-center";
                    uploadStatus.innerText = data.message;
                }
            } catch (err) {
                if (uploadStatus) {
                    uploadStatus.className = "mt-3 p-2 px-3 rounded-3 bg-danger-subtle text-danger small fw-semibold text-center";
                    uploadStatus.innerText = "Server connection lost.";
                }
            }
        }
    }

    window.handleRagSubmit = async function (event) {
        if (event) event.preventDefault();
        const promptInput = document.getElementById("ragPromptInput");
        const sendBtn = document.getElementById("ragSendBtn");
        if (!promptInput) return;

        const prompt = promptInput.value.trim();
        if (!prompt) return;

        promptInput.value = "";
        appendUserRagMessage(prompt);

        promptInput.disabled = true;
        if (sendBtn) sendBtn.disabled = true;

        try {
            const response = await fetch(`/Rag/Query?prompt=${encodeURIComponent(prompt)}`);
            const data = await response.json();

            if (data.success) {
                appendAiRagMessage(data.response, false);
            } else {
                appendAiRagMessage(data.message, true);
            }
        } catch (err) {
            appendAiRagMessage("Error communicating with context query runner.", true);
        } finally {
            promptInput.disabled = false;
            if (sendBtn) sendBtn.disabled = false;
            promptInput.focus();
        }
    };

    function appendUserRagMessage(text) {
        const container = document.getElementById("messageContainer");
        if (!container) return;

        const row = document.createElement("div");
        row.className = "msg-user-row";

        const bubble = document.createElement("div");
        bubble.className = "msg-user-bubble";
        bubble.textContent = text;

        row.appendChild(bubble);
        container.appendChild(row);

        const history = document.getElementById("ragChatHistory");
        if (history) history.scrollTop = history.scrollHeight;
    }

    function appendAiRagMessage(text, isError) {
        const container = document.getElementById("messageContainer");
        if (!container) return;

        const row = document.createElement("div");
        row.className = "msg-ai-row";

        const badgeClass = isError ? "bg-danger" : "";
        const textClass = isError ? "text-danger" : "";

        row.innerHTML = `
            <div class="ai-badge ${badgeClass}">RAG</div>
            <div class="markdown-body ${textClass}">${renderMarkdown(text)}</div>
        `;
        container.appendChild(row);

        const history = document.getElementById("ragChatHistory");
        if (history) history.scrollTop = history.scrollHeight;
    }
    function syncItemProgressToSql(checkbox) {
        const itemUid = checkbox?.dataset?.itemUid;
        if (!itemUid || itemUid === "00000000-0000-0000-0000-000000000000") return;

        fetch("/Course/ToggleProgress", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                itemUid: itemUid,
                isCompleted: checkbox.checked
            })
        }).catch(() => { });
    }

    function initCurriculumChecklist() {
        const checkboxes = document.querySelectorAll(".chk-box");
        const popupLinks = document.querySelectorAll(".curriculum-popup-link");
        const modalEl = document.getElementById("curriculumModal");

        if (!checkboxes.length && !popupLinks.length) return;

        checkboxes.forEach((checkbox) => {
            const key = checkbox.dataset.storageKey;
            const itemUid = checkbox.dataset.itemUid;
            const hasValidSqlUid = itemUid && itemUid !== "00000000-0000-0000-0000-000000000000";

            if (hasValidSqlUid) {
                const isChecked = checkbox.checked;
                if (key) localStorage.setItem(key, isChecked ? "true" : "false");
                applyRowCompletedStyle(checkbox, isChecked);
            } else if (key) {
                const isChecked = localStorage.getItem(key) === "true";
                checkbox.checked = isChecked;
                applyRowCompletedStyle(checkbox, isChecked);
            }

            checkbox.addEventListener("change", () => {
                if (key) {
                    localStorage.setItem(key, checkbox.checked ? "true" : "false");
                }
                applyRowCompletedStyle(checkbox, checkbox.checked);
                recalculateCurriculumProgress();
                syncItemProgressToSql(checkbox);
            });
        });

        popupLinks.forEach((link) => {
            link.addEventListener("click", (e) => {
                e.preventDefault();

                const row = link.closest(".custom-checklist-row");
                activePopupCheckbox = row ? row.querySelector(".chk-box") : null;

                const titleEl = document.getElementById("modalQuestionTitle");
                const bodyEl = document.getElementById("modalAnswerBody");

                if (titleEl) titleEl.textContent = link.dataset.title || "Concept Explanation";
                if (bodyEl) bodyEl.innerHTML = link.dataset.answer || "";

                if (modalEl && typeof bootstrap !== "undefined") {
                    bootstrap.Modal.getOrCreateInstance(modalEl).show();
                }
            });
        });

        if (modalEl) {
            modalEl.addEventListener("hidden.bs.modal", () => {
                if (!activePopupCheckbox) return;

                if (!activePopupCheckbox.checked) {
                    activePopupCheckbox.checked = true;
                    const key = activePopupCheckbox.dataset.storageKey;
                    if (key) {
                        localStorage.setItem(key, "true");
                    }
                    applyRowCompletedStyle(activePopupCheckbox, true);
                    recalculateCurriculumProgress();
                    syncItemProgressToSql(activePopupCheckbox);
                }

                activePopupCheckbox = null;
            });
        }

        recalculateCurriculumProgress();
    }

    function updateDashboardUI(overallPct, weekPercentages) {
        const totalBar = document.getElementById("totalCourseProgressBar");
        if (totalBar) {
            totalBar.style.width = `${overallPct}%`;
            totalBar.textContent = `${overallPct}%`;
        }

        for (let w = 1; w <= 8; w++) {
            const pct = weekPercentages[w] || 0;
            const tileBar = document.getElementById(`tileProgressBar-W${w}`);
            const tileText = document.getElementById(`progress-text-W${w}`);
            const statusBadge = document.getElementById(`badge-status-W${w}`);

            if (tileBar) tileBar.style.width = `${pct}%`;
            if (tileText) tileText.textContent = `${pct}% ready`;
            if (statusBadge) {
                if (pct === 100) {
                    statusBadge.classList.remove("d-none");
                } else {
                    statusBadge.classList.add("d-none");
                }
            }
        }
    }

    function computeLocalFallbackProgress() {
        const totals = window.trueWeekItemTotals || {};
        const weekPercentages = {};
        let grandTotal = 0;
        let grandCompleted = 0;

        for (let w = 1; w <= 8; w++) {
            const weekTotal = Number(totals[w] || totals[String(w)] || 0);
            let weekCompleted = 0;
            const prefix = `W${w}-Day`;

            for (let i = 0; i < localStorage.length; i++) {
                const key = localStorage.key(i);
                if (key && key.startsWith(prefix) && localStorage.getItem(key) === "true") {
                    weekCompleted++;
                }
            }

            if (weekTotal > 0 && weekCompleted > weekTotal) {
                weekCompleted = weekTotal;
            }

            weekPercentages[w] = weekTotal > 0 ? Math.round((weekCompleted / weekTotal) * 100) : 0;
            grandTotal += weekTotal;
            grandCompleted += weekCompleted;
        }

        const overallPct = grandTotal > 0 ? Math.round((grandCompleted / grandTotal) * 100) : 0;
        return { overallPct, weekPercentages, grandCompleted };
    }

    async function initDashboardProgress() {
        const totalBar = document.getElementById("totalCourseProgressBar");
        if (!totalBar) return;

        const localFallback = computeLocalFallbackProgress();

        try {
            const response = await fetch("/Course/ProgressSummary");
            const data = await response.json();

            if (data.success && data.summary) {
                const summary = data.summary;
                const rawWeeks = summary.weeks || summary.Weeks || summary.weekProgress || summary.WeekProgress || summary.modules || summary.Modules || {};
                const weekPercentages = {};
                let hasAnyWeekValue = false;

                if (Array.isArray(rawWeeks)) {
                    rawWeeks.forEach((item, idx) => {
                        const keyStr = String(item.weekKey || item.WeekKey || item.key || item.Key || (idx + 1));
                        const numMatch = keyStr.match(/(\d+)/);
                        const wNum = numMatch ? parseInt(numMatch[1], 10) : (idx + 1);
                        const pct = Math.round(item.percentage ?? item.Percentage ?? item.progress ?? item.Progress ?? 0);
                        weekPercentages[wNum] = pct;
                        if (pct > 0) hasAnyWeekValue = true;
                    });
                } else {
                    for (let w = 1; w <= 8; w++) {
                        const weekData = rawWeeks[`week${w}`] || rawWeeks[`Week${w}`] || rawWeeks[w] || rawWeeks[String(w)];
                        const pct = typeof weekData === "number"
                            ? Math.round(weekData)
                            : weekData
                                ? Math.round(weekData.percentage ?? weekData.Percentage ?? weekData.progress ?? weekData.Progress ?? 0)
                                : 0;
                        weekPercentages[w] = pct;
                        if (pct > 0) hasAnyWeekValue = true;
                    }
                }

                const sqlOverallPct = Math.round(summary.percentage ?? summary.Percentage ?? summary.overallPercentage ?? summary.OverallPercentage ?? 0);

                if (!hasAnyWeekValue && localFallback.grandCompleted > 0) {
                    for (let w = 1; w <= 8; w++) {
                        weekPercentages[w] = localFallback.weekPercentages[w] || 0;
                    }
                }

                const finalOverallPct = sqlOverallPct > 0 ? sqlOverallPct : localFallback.overallPct;
                updateDashboardUI(finalOverallPct, weekPercentages);
                return;
            }
        } catch (err) {
            console.error("Failed to load SQL progress summary:", err);
        }

        updateDashboardUI(localFallback.overallPct, localFallback.weekPercentages);
    }

    function applyRowCompletedStyle(checkbox, isCompleted) {
        const row = checkbox.closest(".custom-checklist-row");
        if (!row) return;

        if (isCompleted) {
            row.classList.add("is-completed");
        } else {
            row.classList.remove("is-completed");
        }
    }

    function recalculateCurriculumProgress() {
        let totalItems = 0;
        let totalCompleted = 0;

        document.querySelectorAll(".day-accordion-group").forEach((dayGroup) => {
            const boxes = dayGroup.querySelectorAll(".chk-box");
            const dayTotal = boxes.length;
            let dayCompleted = 0;

            boxes.forEach((cb) => {
                if (cb.checked) dayCompleted++;
            });

            totalItems += dayTotal;
            totalCompleted += dayCompleted;

            const dayPercent = dayTotal > 0 ? Math.round((dayCompleted / dayTotal) * 100) : 0;
            const miniBar = dayGroup.querySelector(".day-mini-progress");
            const miniText = dayGroup.querySelector(".day-progress-text");

            if (miniBar) miniBar.style.width = `${dayPercent}%`;
            if (miniText) miniText.textContent = `${dayPercent}%`;
        });

        const overallPercent = totalItems > 0 ? Math.round((totalCompleted / totalItems) * 100) : 0;
        const overallText = document.getElementById("moduleProgressPercentText");
        const overallBar = document.getElementById("moduleProgressBar");

        if (overallText) overallText.textContent = `${overallPercent}%`;
        if (overallBar) overallBar.style.width = `${overallPercent}%`;
    }

    window.resetChecklist = function () {
        document.querySelectorAll(".chk-box").forEach((checkbox) => {
            const key = checkbox.dataset.storageKey;
            if (key) localStorage.removeItem(key);
            checkbox.checked = false;
            applyRowCompletedStyle(checkbox, false);
        });
        recalculateCurriculumProgress();

        const accordion = document.querySelector("[id^='checklistAccordion-W']");
        const weekMatch = accordion?.id?.match(/checklistAccordion-W(\d+)/);
        const weekKey = weekMatch ? `week${weekMatch[1]}` : null;

        fetch("/Course/ResetProgress", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ weekKey })
        }).catch((err) => console.error("SQL reset failed:", err));
    };

    window.useStarterPrompt = function (promptText) {
        if (!dom.input || !promptText || isStreaming) return;
        dom.input.value = promptText;
        autoResizeInput();
        handleSendMessage();
    };

    window.handleChatSubmit = function (event) {
        if (event) event.preventDefault();
        if (isStreaming) {
            stopGeneration();
        } else {
            handleSendMessage();
        }
    };
})();