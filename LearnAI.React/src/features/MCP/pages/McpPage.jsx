import McpWindow from '../components/McpWindow';

const McpPage = () => {
    return (
        <div className="mcp-workspace-page">
            <div className="modern-page-header" style={{ maxWidth: '760px', margin: '0 auto 28px auto' }}>
                <span className="modern-eyebrow">Model Context Protocol</span>
                <h1 className="modern-title">MCP Tool Pipeline Runner</h1>
                <p className="modern-subtitle">
                    Synchronously route structured JSON payloads into active Model Context Protocol server loops.
                </p>
            </div>

            <McpWindow />
        </div>
    );
};

export default McpPage;
