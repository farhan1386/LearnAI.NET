import { useState } from 'react';
import AgentWindow from '../components/AgentWindow';

const AgentPage = () => {
    const [selectedEngine, setSelectedEngine] = useState('SemanticKernel');

    return (
        <div className="agent-workspace-page">
            <div className="agent-page-top">
                <div>
                    <span className="modern-eyebrow">Autonomous Orchestration</span>
                    <h1 className="modern-title">Agent Workspace</h1>
                    <p className="modern-subtitle">
                        Decompose complex objectives into multi-agent execution plans and inspect live reasoning traces.
                    </p>
                </div>

                <div className="ai-model-pill" style={{ padding: '6px 16px' }}>
                    <span className="ai-status-dot"></span>
                    <span className="agent-engine-label">Engine:</span>
                    <select
                        value={selectedEngine}
                        onChange={(e) => setSelectedEngine(e.target.value)}
                        className="ai-model-select"
                        aria-label="Orchestration Infrastructure"
                    >
                        <option value="SemanticKernel">Semantic Kernel</option>
                        <option value="McpMesh">MCP Infrastructure</option>
                    </select>
                </div>
            </div>

            <AgentWindow engine={selectedEngine} />
        </div>
    );
};

export default AgentPage;