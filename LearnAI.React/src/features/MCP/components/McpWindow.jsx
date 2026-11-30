import { useState } from 'react';
import mcpService from '../Services/mcpService';

const SAMPLE_PRESETS = [
    {
        label: 'Math Multiply',
        serverName: 'LocalMathServer',
        toolName: 'calculate',
        argumentsJson: JSON.stringify({ a: 10, b: 5, op: 'multiply' }, null, 2)
    },
    {
        label: 'Weather Forecast',
        serverName: 'LocalWeatherServer',
        toolName: 'get_weather',
        argumentsJson: JSON.stringify({ city: 'Jaipur', days: 3 }, null, 2)
    }
];

const McpWindow = () => {
    const [serverName, setServerName] = useState('LocalMathServer');
    const [toolName, setToolName] = useState('');
    const [argumentsJson, setArgumentsJson] = useState('{\n  "a": 10,\n  "b": 5,\n  "op": "multiply"\n}');
    const [loading, setLoading] = useState(false);
    const [errorMessage, setErrorMessage] = useState('');
    const [resultOutput, setResultOutput] = useState('');

    const applyPreset = (preset) => {
        setServerName(preset.serverName);
        setToolName(preset.toolName);
        setArgumentsJson(preset.argumentsJson);
        setErrorMessage('');
    };

    const handleExecute = async (e) => {
        e.preventDefault();
        if (!serverName.trim() || !toolName.trim() || loading) return;

        setErrorMessage('');
        setResultOutput('');

        let parsedArgs = {};
        if (argumentsJson.trim()) {
            try {
                parsedArgs = JSON.parse(argumentsJson);
            } catch {
                setErrorMessage('Invalid JSON syntax in Arguments payload. Please check braces and quotes.');
                return;
            }
        }

        setLoading(true);
        try {
            const response = await mcpService.executeTool({
                serverName: serverName.trim(),
                toolName: toolName.trim(),
                arguments: parsedArgs
            });

            const cleanResult = response?.result ?? response?.Result ?? response;
            setResultOutput(
                typeof cleanResult === 'object'
                    ? JSON.stringify(cleanResult, null, 2)
                    : String(cleanResult)
            );
        } catch (error) {
            console.error(error);
            const serverErr =
                error.originalError?.response?.data?.error ??
                error.originalError?.response?.data?.Error ??
                error.message ??
                'Failed to dispatch MCP tool invocation.';
            setErrorMessage(String(serverErr));
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="mcp-stack">
            {errorMessage && (
                <div className="mcp-error-alert" role="alert">
                    <strong>Invocation Error:</strong> {errorMessage}
                </div>
            )}

            <div className="modern-card mcp-form-card">
                <div className="mcp-presets-bar">
                    <span className="progress-meta-label">Quick Presets:</span>
                    <div className="mcp-presets-list">
                        {SAMPLE_PRESETS.map((preset, idx) => (
                            <button
                                key={idx}
                                type="button"
                                className="week-tab-pill"
                                style={{ padding: '4px 12px', fontSize: '0.78rem' }}
                                onClick={() => applyPreset(preset)}
                            >
                                {preset.label}
                            </button>
                        ))}
                    </div>
                </div>

                <form onSubmit={handleExecute} className="mcp-form-body">
                    <div>
                        <label className="progress-meta-label gateway-field-label">
                            Target Server Name
                        </label>
                        <input
                            type="text"
                            value={serverName}
                            onChange={(e) => setServerName(e.target.value)}
                            className="modern-input mcp-mono-input"
                            placeholder="e.g., LocalMathServer"
                            required
                        />
                    </div>

                    <div>
                        <label className="progress-meta-label gateway-field-label">
                            Tool Name (Method)
                        </label>
                        <input
                            type="text"
                            value={toolName}
                            onChange={(e) => setToolName(e.target.value)}
                            className="modern-input mcp-mono-input"
                            placeholder="e.g., calculate, get_weather"
                            required
                        />
                    </div>

                    <div>
                        <label className="progress-meta-label gateway-field-label">
                            Arguments (JSON Payload)
                        </label>
                        <textarea
                            rows={5}
                            value={argumentsJson}
                            onChange={(e) => setArgumentsJson(e.target.value)}
                            className="modern-input mcp-mono-input"
                            style={{ resize: 'vertical', lineHeight: 1.5 }}
                        />
                    </div>

                    <button
                        type="submit"
                        disabled={loading}
                        className="btn-modern-primary mcp-submit-btn"
                    >
                        {loading ? 'Dispatching Payload...' : 'Dispatch Invocation Request'}
                    </button>
                </form>
            </div>

            {resultOutput && (
                <div className="modern-card">
                    <div className="modern-card-header">
                        <span>Execution Pipeline Return Result</span>
                        <span className="done-pill-badge">200 OK</span>
                    </div>
                    <div style={{ padding: '18px' }}>
                        <div className="modern-terminal" style={{ color: '#34d399', overflowX: 'auto', whiteSpace: 'pre-wrap' }}>
                            {resultOutput}
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default McpWindow;
