import { useState, useEffect } from 'react';
import kernelService from '../Services/kernelService';

const KernelWindow = () => {
    const [activeTab, setActiveTab] = useState('plan');
    const [plugins, setPlugins] = useState([]);

    const [goal, setGoal] = useState('');
    const [workflowInput, setWorkflowInput] = useState('');
    const [initialState, setInitialState] = useState('Start');

    const [memoryContent, setMemoryContent] = useState('');
    const [memoryDesc, setMemoryDesc] = useState('');
    const [searchQuery, setSearchQuery] = useState('');
    const [memoryResults, setMemoryResults] = useState([]);

    const [loading, setLoading] = useState(false);
    const [output, setOutput] = useState('');
    const [statusMessage, setStatusMessage] = useState('');
    const [errorMessage, setErrorMessage] = useState('');

    useEffect(() => {
        let mounted = true;
        kernelService
            .getPlugins()
            .then((data) => {
                if (mounted && Array.isArray(data)) {
                    setPlugins(data);
                }
            })
            .catch(() => { });
        return () => {
            mounted = false;
        };
    }, []);

    const clearFeedback = () => {
        setOutput('');
        setStatusMessage('');
        setErrorMessage('');
    };

    const extractError = (err, fallback) => {
        const resp = err.originalError?.response?.data;
        return (
            (typeof resp === 'string' ? resp : null) ??
            resp?.Error ??
            resp?.error ??
            resp?.message ??
            err.message ??
            fallback
        );
    };

    const handlePlanSubmit = async (e) => {
        e.preventDefault();
        if (!goal.trim() || loading) return;

        setLoading(true);
        clearFeedback();
        try {
            const data = await kernelService.executePlan(goal.trim());
            setOutput(data?.output ?? data?.Output ?? 'Plan executed with no output.');
        } catch (err) {
            setErrorMessage(String(extractError(err, 'Failed to execute kernel plan.')));
        } finally {
            setLoading(false);
        }
    };

    const handleWorkflowSubmit = async (e) => {
        e.preventDefault();
        if (!workflowInput.trim() || loading) return;

        setLoading(true);
        clearFeedback();
        try {
            const data = await kernelService.runWorkflow(
                workflowInput.trim(),
                initialState.trim() || 'Start'
            );
            setOutput(data?.output ?? data?.Output ?? 'Workflow finished.');
        } catch (err) {
            setErrorMessage(String(extractError(err, 'Failed to run state workflow.')));
        } finally {
            setLoading(false);
        }
    };

    const handleSaveMemory = async (e) => {
        e.preventDefault();
        if (!memoryContent.trim() || loading) return;

        setLoading(true);
        clearFeedback();
        try {
            const data = await kernelService.saveMemory(
                memoryContent.trim(),
                memoryDesc.trim()
            );
            setStatusMessage(data?.message ?? data?.Message ?? 'Memory saved to vector store.');
            setMemoryContent('');
            setMemoryDesc('');
        } catch (err) {
            setErrorMessage(String(extractError(err, 'Failed to save semantic memory.')));
        } finally {
            setLoading(false);
        }
    };

    const handleSearchMemory = async (e) => {
        e.preventDefault();
        if (!searchQuery.trim() || loading) return;

        setLoading(true);
        clearFeedback();
        setMemoryResults([]);
        try {
            const data = await kernelService.searchMemory(searchQuery.trim(), 3);
            const list = Array.isArray(data) ? data : [];
            setMemoryResults(list);
            if (list.length === 0) {
                setStatusMessage('No matching semantic memories found.');
            }
        } catch (err) {
            setErrorMessage(String(extractError(err, 'Failed to search semantic memory.')));
        } finally {
            setLoading(false);
        }
    };
    return (
        <div className="tools-stack">
            <div className="modern-card" style={{ padding: '16px 20px' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '12px' }}>
                    <div style={{ display: 'flex', gap: '8px', flexWrap: 'wrap' }}>
                        <button
                            type="button"
                            className={`week-tab-pill ${activeTab === 'plan' ? 'is-active' : ''}`}
                            onClick={() => { setActiveTab('plan'); clearFeedback(); }}
                        >
                            Multi-Step Planner
                        </button>
                        <button
                            type="button"
                            className={`week-tab-pill ${activeTab === 'workflow' ? 'is-active' : ''}`}
                            onClick={() => { setActiveTab('workflow'); clearFeedback(); }}
                        >
                            State Machine Workflow
                        </button>
                        <button
                            type="button"
                            className={`week-tab-pill ${activeTab === 'memory' ? 'is-active' : ''}`}
                            onClick={() => { setActiveTab('memory'); clearFeedback(); }}
                        >
                            Semantic Memory
                        </button>
                    </div>

                    {plugins.length > 0 && (
                        <div style={{ display: 'flex', alignItems: 'center', gap: '6px', flexWrap: 'wrap' }}>
                            <span className="progress-meta-label" style={{ marginRight: '4px' }}>Loaded Plugins:</span>
                            {plugins.map((p, i) => (
                                <span key={i} className="week-pill-badge day-num-pill">
                                    {p.pluginName ?? p.PluginName}
                                </span>
                            ))}
                        </div>
                    )}
                </div>
            </div>

            {activeTab === 'plan' && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Auto Function Calling Planner</span>
                        <span className="week-pill-badge day-num-pill">POST /api/kernel/plan</span>
                    </div>
                    <form onSubmit={handlePlanSubmit} className="tools-form-body">
                        <div>
                            <label className="progress-meta-label gateway-field-label">
                                Goal or Math / Date Query
                            </label>
                            <div className="gateway-benchmark-form">
                                <input
                                    type="text"
                                    value={goal}
                                    onChange={(e) => setGoal(e.target.value)}
                                    placeholder="e.g., What date will it be 45 days from today, and what is 128 + 372?"
                                    disabled={loading}
                                    className="modern-input gateway-prompt-input"
                                    required
                                />
                                <button
                                    type="submit"
                                    disabled={loading}
                                    className="btn-modern-primary gateway-submit-btn"
                                >
                                    {loading ? 'Planning...' : 'Execute Plan'}
                                </button>
                            </div>
                        </div>
                    </form>
                </div>
            )}

            {activeTab === 'workflow' && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Step-Wise State Workflow</span>
                        <span className="week-pill-badge day-num-pill">POST /api/kernel/workflow</span>
                    </div>
                    <form onSubmit={handleWorkflowSubmit} className="tools-form-body">
                        <div className="tools-options-grid">
                            <div>
                                <label className="progress-meta-label gateway-field-label">
                                    Initial State
                                </label>
                                <input
                                    type="text"
                                    value={initialState}
                                    onChange={(e) => setInitialState(e.target.value)}
                                    placeholder="Start"
                                    disabled={loading}
                                    className="modern-input mcp-mono-input"
                                />
                            </div>
                            <div>
                                <label className="progress-meta-label gateway-field-label">
                                    Workflow Task Input
                                </label>
                                <input
                                    type="text"
                                    value={workflowInput}
                                    onChange={(e) => setWorkflowInput(e.target.value)}
                                    placeholder="Describe the task to route through state transitions..."
                                    disabled={loading}
                                    className="modern-input"
                                    required
                                />
                            </div>
                        </div>
                        <div style={{ display: 'flex', justifyContent: 'flex-end' }}>
                            <button
                                type="submit"
                                disabled={loading}
                                className="btn-modern-primary gateway-submit-btn"
                            >
                                {loading ? 'Running...' : 'Run Workflow'}
                            </button>
                        </div>
                    </form>
                </div>
            )}
            {activeTab === 'memory' && (
                <div className="tools-options-grid">
                    <div className="modern-card">
                        <div className="modern-card-header">
                            <span>Upsert Vector Memory</span>
                            <span className="week-pill-badge day-num-pill">POST /api/kernel/memory</span>
                        </div>
                        <form onSubmit={handleSaveMemory} className="tools-form-body">
                            <div>
                                <label className="progress-meta-label gateway-field-label">Fact / Content</label>
                                <input
                                    type="text"
                                    value={memoryContent}
                                    onChange={(e) => setMemoryContent(e.target.value)}
                                    placeholder="e.g., LearnAI uses .NET 10 and Ollama phi3 locally."
                                    disabled={loading}
                                    className="modern-input"
                                    required
                                />
                            </div>
                            <div>
                                <label className="progress-meta-label gateway-field-label">Metadata Description</label>
                                <input
                                    type="text"
                                    value={memoryDesc}
                                    onChange={(e) => setMemoryDesc(e.target.value)}
                                    placeholder="Architecture note"
                                    disabled={loading}
                                    className="modern-input"
                                />
                            </div>
                            <button
                                type="submit"
                                disabled={loading}
                                className="btn-modern-primary gateway-submit-btn"
                            >
                                {loading ? 'Saving...' : 'Save to Vector Store'}
                            </button>
                        </form>
                    </div>

                    <div className="modern-card">
                        <div className="modern-card-header">
                            <span>Semantic Similarity Search</span>
                            <span className="week-pill-badge day-num-pill">GET /api/kernel/memory/search</span>
                        </div>
                        <form onSubmit={handleSearchMemory} className="tools-form-body">
                            <div>
                                <label className="progress-meta-label gateway-field-label">Search Query</label>
                                <input
                                    type="text"
                                    value={searchQuery}
                                    onChange={(e) => setSearchQuery(e.target.value)}
                                    placeholder="e.g., Which local AI model does LearnAI use?"
                                    disabled={loading}
                                    className="modern-input"
                                    required
                                />
                            </div>
                            <button
                                type="submit"
                                disabled={loading}
                                className="btn-modern-primary gateway-submit-btn"
                            >
                                {loading ? 'Searching...' : 'Search Memory'}
                            </button>
                        </form>
                    </div>
                </div>
            )}

            {errorMessage && (
                <div className="mcp-error-alert" role="alert">
                    <strong>Kernel Error:</strong> {errorMessage}
                </div>
            )}

            {statusMessage && (
                <div className="rag-upload-status is-success">
                    {statusMessage}
                </div>
            )}

            {memoryResults.length > 0 && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Top Semantic Matches</span>
                        <span className="done-pill-badge">{memoryResults.length} Found</span>
                    </div>
                    <div style={{ padding: '18px', display: 'flex', flexDirection: 'column', gap: '10px' }}>
                        {memoryResults.map((rec, i) => (
                            <div
                                key={rec.id ?? rec.Id ?? i}
                                className="checklist-item-row"
                                style={{ flexDirection: 'column', alignItems: 'flex-start', gap: '4px' }}
                            >
                                <strong style={{ color: 'var(--text-primary)' }}>
                                    {rec.content ?? rec.Content}
                                </strong>
                                {(rec.description ?? rec.Description) && (
                                    <span style={{ fontSize: '0.82rem', color: 'var(--text-muted)' }}>
                                        {rec.description ?? rec.Description}
                                    </span>
                                )}
                            </div>
                        ))}
                    </div>
                </div>
            )}

            {output && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Kernel Execution Result</span>
                        <span className="done-pill-badge">Completed</span>
                    </div>
                    <div style={{ padding: '18px' }}>
                        <div className="modern-terminal" style={{ whiteSpace: 'pre-wrap', maxHeight: '420px', overflowY: 'auto' }}>
                            {output}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default KernelWindow;