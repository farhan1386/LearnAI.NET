import { useState, useRef, useEffect } from 'react';
import ragService from '../Services/RagServices';

const RagWindow = () => {
    const [isDragging, setIsDragging] = useState(false);
    const [uploading, setUploading] = useState(false);
    const [isDocumentReady, setIsDocumentReady] = useState(false);
    const [uploadStatus, setUploadStatus] = useState(null);

    const [messages, setMessages] = useState([
        {
            role: 'assistant',
            text: 'Upload a PDF document in the left panel to start executing semantic vector searches against your content.',
            isError: false
        }
    ]);
    const [prompt, setPrompt] = useState('');
    const [querying, setQuerying] = useState(false);

    const fileInputRef = useRef(null);
    const bottomRef = useRef(null);

    useEffect(() => {
        bottomRef.current?.scrollIntoView({ behavior: 'smooth' });
    }, [messages, querying]);

    const processFileUpload = async (file) => {
        if (!file || uploading) return;

        setUploading(true);
        setUploadStatus({ type: 'info', text: 'Vectorizing document chunks...' });

        try {
            const data = await ragService.uploadPdf(file);
            const isSuccess = data?.success ?? data?.Success ?? true;
            const msg = data?.message ?? data?.Message ?? `Indexed "${file.name}" successfully.`;

            if (isSuccess) {
                setUploadStatus({ type: 'success', text: msg });
                setIsDocumentReady(true);
            } else {
                setUploadStatus({ type: 'error', text: msg });
            }
        } catch (err) {
            const respData = err.originalError?.response?.data;
            const serverMsg =
                (typeof respData === 'string' ? respData : null) ??
                respData?.Error ??
                respData?.error ??
                respData?.message ??
                err.message ??
                'Server connection lost.';
            setUploadStatus({ type: 'error', text: String(serverMsg) });
        } finally {
            setUploading(false);
            if (fileInputRef.current) {
                fileInputRef.current.value = '';
            }
        }
    };

    const handleDrop = (e) => {
        e.preventDefault();
        setIsDragging(false);
        if (e.dataTransfer.files?.length) {
            processFileUpload(e.dataTransfer.files[0]);
        }
    };

    const handleFileChange = (e) => {
        if (e.target.files?.length) {
            processFileUpload(e.target.files[0]);
        }
    };

    const handleQuerySubmit = async (e) => {
        e.preventDefault();
        const trimmed = prompt.trim();
        if (!trimmed || querying || !isDocumentReady) return;

        setPrompt('');
        setMessages((prev) => [...prev, { role: 'user', text: trimmed, isError: false }]);
        setQuerying(true);

        try {
            const data = await ragService.query(trimmed);
            const isSuccess = data?.success ?? data?.Success ?? true;
            const replyText =
                data?.response ??
                data?.Response ??
                data?.answer ??
                data?.message ??
                'No matching context found.';

            setMessages((prev) => [
                ...prev,
                { role: 'assistant', text: replyText, isError: !isSuccess }
            ]);
        } catch (err) {
            const respData = err.originalError?.response?.data;
            const errText =
                (typeof respData === 'string' ? respData : null) ??
                respData?.Error ??
                respData?.error ??
                respData?.message ??
                err.message ??
                'Error communicating with context query runner.';
            setMessages((prev) => [
                ...prev,
                { role: 'assistant', text: String(errText), isError: true }
            ]);
        } finally {
            setQuerying(false);
        }
    };
    return (
        <div className="rag-shell">
            <aside className="rag-sidebar">
                <div className="rag-sidebar-inner">
                    <div>
                        <span className="modern-eyebrow" style={{ marginBottom: '8px' }}>
                            Vector Store
                        </span>
                        <h2 className="rag-sidebar-title">Knowledge Base</h2>
                        <p className="rag-sidebar-desc">
                            Upload a PDF to index chunks for semantic Q&amp;A.
                        </p>
                    </div>

                    <div
                        className={`upload-drop-zone ${isDragging ? 'dragover' : ''}`}
                        onClick={() => fileInputRef.current?.click()}
                        onDragOver={(e) => {
                            e.preventDefault();
                            setIsDragging(true);
                        }}
                        onDragLeave={() => setIsDragging(false)}
                        onDrop={handleDrop}
                    >
                        <div className="upload-icon-badge" style={{ marginBottom: '10px' }}>
                            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                                <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4" />
                                <polyline points="17 8 12 3 7 8" />
                                <line x1="12" y1="3" x2="12" y2="15" />
                            </svg>
                        </div>
                        <span className="rag-drop-primary">Drag &amp; Drop PDF here</span>
                        <span className="rag-drop-secondary">or click to browse files</span>
                        <input
                            ref={fileInputRef}
                            type="file"
                            accept=".pdf"
                            onChange={handleFileChange}
                            style={{ display: 'none' }}
                        />
                    </div>

                    {uploadStatus && (
                        <div className={`rag-upload-status is-${uploadStatus.type}`}>
                            {uploadStatus.text}
                        </div>
                    )}

                    <div className="rag-sidebar-footer">
                        <span className="ai-status-dot"></span>
                        <span>Local Embedding Pipeline</span>
                    </div>
                </div>
            </aside>

            <section className="rag-main">
                <div className="ai-chat-topbar">
                    <div className="ai-topbar-left">
                        <div className="ai-model-pill">
                            <span className="ai-status-dot"></span>
                            <span style={{ fontSize: '0.85rem', fontWeight: 600, color: 'var(--text-primary)' }}>
                                RAG Semantic Search
                            </span>
                        </div>
                    </div>
                </div>

                <div className="ai-chat-viewport">
                    <div className="rag-chat-container">
                        {messages.map((msg, idx) =>
                            msg.role === 'user' ? (
                                <div key={idx} className="msg-user-row">
                                    <div className="msg-user-bubble">{msg.text}</div>
                                </div>
                            ) : (
                                <div key={idx} className="msg-ai-row">
                                    <div
                                        className="ai-badge"
                                        style={msg.isError ? { background: '#ef4444' } : undefined}
                                    >
                                        RAG
                                    </div>
                                    <div
                                        className="markdown-body"
                                        style={{
                                            whiteSpace: 'pre-wrap',
                                            color: msg.isError ? '#dc2626' : undefined
                                        }}
                                    >
                                        {msg.text}
                                    </div>
                                </div>
                            )
                        )}

                        {querying && (
                            <div className="msg-ai-row">
                                <div className="ai-badge">RAG</div>
                                <div className="markdown-body">
                                    <div className="typing-dots">
                                        <span></span>
                                        <span></span>
                                        <span></span>
                                    </div>
                                </div>
                            </div>
                        )}
                        <div ref={bottomRef} />
                    </div>
                </div>

                <div className="ai-composer-region">
                    <div className="rag-chat-container">
                        <form onSubmit={handleQuerySubmit}>
                            <div className="ai-composer-card">
                                <input
                                    type="text"
                                    value={prompt}
                                    onChange={(e) => setPrompt(e.target.value)}
                                    placeholder={
                                        isDocumentReady
                                            ? 'Ask a question about your processed PDF...'
                                            : 'Upload a PDF first to enable semantic search...'
                                    }
                                    disabled={!isDocumentReady || querying}
                                    className="ai-composer-input"
                                />
                                <button
                                    type="submit"
                                    disabled={!isDocumentReady || querying}
                                    className="ai-composer-submit"
                                    aria-label="Send query"
                                >
                                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                                        <line x1="12" y1="19" x2="12" y2="5" />
                                        <polyline points="5 12 12 5 19 12" />
                                    </svg>
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            </section>
        </div>
    );
};

export default RagWindow;