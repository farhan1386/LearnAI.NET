import { useState } from 'react';
import ChatWindow from '../components/ChatWindow';

const ChatPage = () => {
    const [selectedModel, setSelectedModel] = useState('phi4:latest');
    const [temperature, setTemperature] = useState(0.7);
    const [drawerOpen, setDrawerOpen] = useState(false);
    const [chatResetKey, setChatResetKey] = useState(0);

    const handleNewChat = () => {
        setChatResetKey((prev) => prev + 1);
    };

    return (
        <div className="ai-chat-shell">
            {/* Top Bar */}
            <div className="ai-chat-topbar">
                <div className="ai-topbar-left">
                    <button
                        type="button"
                        className="ai-icon-btn"
                        onClick={() => setDrawerOpen(true)}
                        title="Model & Session Settings"
                        aria-label="Model Settings"
                    >
                        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                            <line x1="4" y1="21" x2="4" y2="14" />
                            <line x1="4" y1="10" x2="4" y2="3" />
                            <line x1="12" y1="21" x2="12" y2="12" />
                            <line x1="12" y1="8" x2="12" y2="3" />
                            <line x1="20" y1="21" x2="20" y2="16" />
                            <line x1="20" y1="12" x2="20" y2="3" />
                            <line x1="1" y1="14" x2="7" y2="14" />
                            <line x1="9" y1="8" x2="15" y2="8" />
                            <line x1="17" y1="16" x2="23" y2="16" />
                        </svg>
                    </button>

                    <div className="ai-model-pill">
                        <span className="ai-status-dot"></span>
                        <select
                            value={selectedModel}
                            onChange={(e) => setSelectedModel(e.target.value)}
                            className="ai-model-select"
                            aria-label="Select AI Model"
                        >
                            <option value="phi4:latest">Phi-4 (Local)</option>
                            <option value="phi3:latest">Phi-3 Mini</option>
                            <option value="llama3.2:latest">Llama 3.2</option>
                            <option value="llama3.2:1b">Llama 3.2 (1B)</option>
                            <option value="all-minilm:latest">All-MiniLM</option>
                        </select>
                    </div>
                </div>

                <div className="ai-topbar-right">
                    <span className="env-badge" style={{ display: 'inline-flex', alignItems: 'center' }}>
                        Temp: {temperature.toFixed(1)}
                    </span>
                    <button type="button" className="ai-btn-new" onClick={handleNewChat}>
                        <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round">
                            <path d="M12 5v14M5 12h14" />
                        </svg>
                        <span>New Chat</span>
                    </button>
                </div>
            </div>

            {/* Main Chat Window */}
            <ChatWindow
                key={chatResetKey}
                model={selectedModel}
                temperature={temperature}
            />

            {/* Slide-Over Parameters Drawer */}
            {drawerOpen && (
                <div className="chat-drawer-backdrop" onClick={() => setDrawerOpen(false)}>
                    <div className="chat-drawer-panel" onClick={(e) => e.stopPropagation()}>
                        <div className="chat-drawer-header">
                            <div>
                                <span className="modern-eyebrow" style={{ marginBottom: '4px' }}>Parameters</span>
                                <h3 className="chat-drawer-title">Model Settings</h3>
                            </div>
                            <button
                                type="button"
                                className="custom-modal-close"
                                onClick={() => setDrawerOpen(false)}
                                aria-label="Close"
                            >
                                &times;
                            </button>
                        </div>

                        <div className="chat-drawer-body">
                            <div>
                                <label className="progress-meta-label" style={{ display: 'block', marginBottom: '8px' }}>
                                    Active Engine Model
                                </label>
                                <select
                                    value={selectedModel}
                                    onChange={(e) => setSelectedModel(e.target.value)}
                                    className="modern-input"
                                    style={{ width: '100%' }}
                                >
                                    <option value="phi4:latest">phi4:latest</option>
                                    <option value="phi3:latest">phi3:latest</option>
                                    <option value="llama3.2:latest">llama3.2:latest</option>
                                    <option value="llama3.2:1b">llama3.2:1b</option>
                                    <option value="all-minilm:latest">all-minilm:latest</option>
                                </select>
                            </div>

                            <div>
                                <div className="progress-meta-row">
                                    <label className="progress-meta-label">Creativity (Temperature)</label>
                                    <span className="week-pill-badge day-num-pill">{temperature.toFixed(1)}</span>
                                </div>
                                <input
                                    type="range"
                                    min="0"
                                    max="1"
                                    step="0.1"
                                    value={temperature}
                                    onChange={(e) => setTemperature(parseFloat(e.target.value))}
                                    style={{ width: '100%', accentColor: 'var(--accent-primary)' }}
                                />
                                <div className="progress-meta-row" style={{ marginTop: '4px', marginBottom: 0 }}>
                                    <span className="progress-meta-sub">Precise (0.0)</span>
                                    <span className="progress-meta-sub">Creative (1.0)</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default ChatPage;