import { useState } from 'react';
import gatewayService from '../Services/gatewayService';

const PROVIDER_NAMES = {
    1: 'Ollama (Local)',
    2: 'OpenAI Cloud',
    3: 'Azure OpenAI',
    4: 'Anthropic Claude',
    5: 'Google Gemini'
};

const GatewayWindow = () => {
    const [activeTab, setActiveTab] = useState('benchmark');

    const [benchmarkPrompt, setBenchmarkPrompt] = useState('');
    const [modelNameOverride, setModelNameOverride] = useState('');
    const [benchmarkLoading, setBenchmarkLoading] = useState(false);
    const [comparisonReport, setComparisonReport] = useState(null);

    const [providerId, setProviderId] = useState('1');
    const [modelOverride, setModelOverride] = useState('');
    const [singlePrompt, setSinglePrompt] = useState('');
    const [singleLoading, setSingleLoading] = useState(false);
    const [singleResponse, setSingleResponse] = useState('');

    const handleBenchmarkSubmit = async (e) => {
        e.preventDefault();
        if (!benchmarkPrompt.trim() || benchmarkLoading) return;

        setBenchmarkLoading(true);
        try {
            const data = await gatewayService.compareBackends(
                benchmarkPrompt.trim(),
                modelNameOverride.trim() || null
            );
            setComparisonReport(data);
        } catch (error) {
            console.error(error);
        } finally {
            setBenchmarkLoading(false);
        }
    };

    const handleSingleSubmit = async (e) => {
        e.preventDefault();
        if (!singlePrompt.trim() || singleLoading) return;

        setSingleLoading(true);
        setSingleResponse('');
        try {
            const data = await gatewayService.switchAndExecute(providerId, modelOverride, singlePrompt);
            const cleanResult = data?.Response ?? data?.response ?? data;
            setSingleResponse(
                typeof cleanResult === 'object' ? JSON.stringify(cleanResult, null, 2) : cleanResult
            );
        } catch (error) {
            console.error(error);
            const originalErrResponse = error.originalError?.response?.data;
            const serverErr = originalErrResponse?.Error ?? originalErrResponse?.error ?? error.message;
            setSingleResponse(`[Error Context Details]: ${serverErr}`);
        } finally {
            setSingleLoading(false);
        }
    };

    const providers = Array.isArray(comparisonReport) ? comparisonReport : [];

    return (
        <div className="gateway-stack">
            <div className="modern-card">
                <div className="gateway-tabs-bar">
                    <button
                        type="button"
                        onClick={() => setActiveTab('benchmark')}
                        className={`week-tab-pill ${activeTab === 'benchmark' ? 'active' : ''}`}
                    >
                        Cross-Provider Benchmarking
                    </button>
                    <button
                        type="button"
                        onClick={() => setActiveTab('single')}
                        className={`week-tab-pill ${activeTab === 'single' ? 'active' : ''}`}
                    >
                        Single Provider Testing
                    </button>
                </div>

                <div className="gateway-tab-body">
                    {activeTab === 'benchmark' ? (
                        <div>
                            <p className="gateway-helper-desc">
                                Broadcast a single uniform test prompt simultaneously across configured providers to compare speed and quality.
                            </p>
                            <form onSubmit={handleBenchmarkSubmit} className="gateway-benchmark-form">
                                <input
                                    type="text"
                                    value={benchmarkPrompt}
                                    onChange={(e) => setBenchmarkPrompt(e.target.value)}
                                    placeholder="Enter a structural benchmark prompt..."
                                    disabled={benchmarkLoading}
                                    className="modern-input gateway-prompt-input"
                                    required
                                />
                                <input
                                    type="text"
                                    value={modelNameOverride}
                                    onChange={(e) => setModelNameOverride(e.target.value)}
                                    placeholder="Global model override..."
                                    disabled={benchmarkLoading}
                                    className="modern-input gateway-override-input"
                                />
                                <button
                                    type="submit"
                                    disabled={benchmarkLoading}
                                    className="btn-modern-primary gateway-submit-btn"
                                >
                                    {benchmarkLoading ? 'Evaluating...' : 'Execute Benchmark'}
                                </button>
                            </form>
                        </div>
                    ) : (
                        <div>
                            <p className="gateway-helper-desc">
                                Target a specific provider infrastructure directly to test conversational capabilities.
                            </p>
                            <form onSubmit={handleSingleSubmit} className="gateway-single-form">
                                <div className="gateway-two-col">
                                    <div>
                                        <label className="progress-meta-label gateway-field-label">
                                            Provider
                                        </label>
                                        <select
                                            value={providerId}
                                            onChange={(e) => setProviderId(e.target.value)}
                                            className="modern-input"
                                            style={{ width: '100%', cursor: 'pointer' }}
                                        >
                                            <option value="1">Ollama (Local Engine)</option>
                                            <option value="2">OpenAI Cloud</option>
                                            <option value="3">Azure OpenAI Platform</option>
                                            <option value="4">Anthropic Claude Proxy</option>
                                            <option value="5">Google Gemini</option>
                                        </select>
                                    </div>

                                    <div>
                                        <label className="progress-meta-label gateway-field-label">
                                            Model Override (Optional)
                                        </label>
                                        <input
                                            type="text"
                                            value={modelOverride}
                                            onChange={(e) => setModelOverride(e.target.value)}
                                            placeholder="Leave blank for provider fallback default..."
                                            className="modern-input"
                                            style={{ width: '100%' }}
                                        />
                                    </div>
                                </div>

                                <div>
                                    <label className="progress-meta-label gateway-field-label">
                                        Instruction Prompt
                                    </label>
                                    <div className="gateway-benchmark-form">
                                        <input
                                            type="text"
                                            value={singlePrompt}
                                            onChange={(e) => setSinglePrompt(e.target.value)}
                                            placeholder="Type your instruction or message for the selected engine..."
                                            disabled={singleLoading}
                                            className="modern-input gateway-prompt-input"
                                            required
                                        />
                                        <button
                                            type="submit"
                                            disabled={singleLoading}
                                            className="btn-modern-primary gateway-submit-btn"
                                        >
                                            {singleLoading ? 'Running...' : 'Send Instruction'}
                                        </button>
                                    </div>
                                </div>
                            </form>
                        </div>
                    )}
                </div>
            </div>

            {activeTab === 'benchmark' && providers.length > 0 && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Cross-Evaluation Matrix</span>
                        <span className="week-pill-badge day-num-pill">{providers.length} Providers</span>
                    </div>
                    <div className="gateway-metrics-body">
                        {providers.map((p, idx) => {
                            const providerNum = p.provider ?? p.Provider ?? 0;
                            const modelUsed = p.modelUsed ?? p.ModelUsed ?? 'Default';
                            const success = p.isSuccess ?? p.IsSuccess ?? false;
                            const errorMessage = p.errorMessage ?? p.ErrorMessage ?? '';
                            const latency = p.latency ?? p.Latency ?? '00:00:00';
                            const name = PROVIDER_NAMES[providerNum] || `Provider #${providerNum}`;

                            return (
                                <div
                                    key={idx}
                                    className={`gateway-metric-row ${success ? 'is-success' : 'is-failed'}`}
                                >
                                    <div className="gateway-metric-top">
                                        <div>
                                            <span className="gateway-provider-name">{name}</span>
                                            <span className="gateway-model-tag">{modelUsed}</span>
                                        </div>
                                        <span className={`gateway-status-pill ${success ? 'success' : 'failed'}`}>
                                            {success ? `Success • ${latency}` : 'Failed'}
                                        </span>
                                    </div>

                                    {!success && errorMessage && (
                                        <div className="gateway-error-trace">
                                            Error trace: {errorMessage}
                                        </div>
                                    )}
                                </div>
                            );
                        })}
                    </div>
                </div>
            )}

            {activeTab === 'single' && singleResponse && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Engine Execution Output</span>
                        <span className="ai-status-dot"></span>
                    </div>
                    <div style={{ padding: '18px' }}>
                        <div className="modern-terminal" style={{ maxHeight: '420px', overflowY: 'auto', whiteSpace: 'pre-wrap' }}>
                            {singleResponse}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default GatewayWindow;