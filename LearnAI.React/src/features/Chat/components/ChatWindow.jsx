import { useState, useEffect, useRef } from 'react';
import chatService from '../Services/chatService';

const STARTER_PROMPTS = [
    {
        tag: 'C# / .NET',
        title: 'Explain Dependency Injection with an example',
        prompt: 'Explain Dependency Injection in C# with a concise code example.'
    },
    {
        tag: 'Performance',
        title: 'IEnumerable vs IQueryable in EF Core',
        prompt: 'Compare IEnumerable vs IQueryable performance in Entity Framework.'
    },
    {
        tag: 'Concurrency',
        title: 'Thread-safe Singleton pattern in C#',
        prompt: 'Write a thread-safe Singleton service in C#.'
    },
    {
        tag: 'Debugging',
        title: 'Prevent async/await deadlocks in ASP.NET',
        prompt: 'How do I fix common async/await deadlocks in ASP.NET Core?'
    }
];

const ChatWindow = ({ model, temperature }) => {
    const [messages, setMessages] = useState([]);
    const [input, setInput] = useState('');
    const [loading, setLoading] = useState(false);
    const [sessionId] = useState(() => crypto.randomUUID());

    const bottomRef = useRef(null);
    const eventSourceRef = useRef(null);
    const textareaRef = useRef(null);

    useEffect(() => {
        bottomRef.current?.scrollIntoView({ behavior: 'smooth' });
    }, [messages]);

    useEffect(() => {
        return () => {
            eventSourceRef.current?.close();
        };
    }, []);

    const stopStreaming = () => {
        if (eventSourceRef.current) {
            eventSourceRef.current.close();
            eventSourceRef.current = null;
        }
        setLoading(false);
    };

    const sendPrompt = (rawText) => {
        if (!rawText.trim() || loading) return;

        const userMessage = rawText.trim();
        setInput('');
        if (textareaRef.current) {
            textareaRef.current.style.height = 'auto';
        }
        setLoading(true);

        setMessages((prev) => [
            ...prev,
            { role: 'user', content: userMessage },
            { role: 'assistant', content: '' }
        ]);

        try {
            const url = chatService.streamUrl(userMessage, sessionId, model, temperature);
            const eventSource = new EventSource(url);
            eventSourceRef.current = eventSource;

            eventSource.onmessage = (event) => {
                let chunk = event.data;
                try {
                    chunk = JSON.parse(event.data);
                } catch {
                    // Fallback if plain text is ever sent
                }

                setMessages((prev) => {
                    const updated = [...prev];
                    const lastIndex = updated.length - 1;
                    updated[lastIndex] = {
                        ...updated[lastIndex],
                        content: updated[lastIndex].content + chunk
                    };
                    return updated;
                });
            };

            eventSource.onerror = () => {
                eventSource.close();
                eventSourceRef.current = null;
                setLoading(false);
            };
        } catch {
            setLoading(false);
        }
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        if (loading) {
            stopStreaming();
        } else {
            sendPrompt(input);
        }
    };

    const handleKeyDown = (e) => {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            if (!loading) sendPrompt(input);
        }
    };

    const handleInputResize = (e) => {
        setInput(e.target.value);
        e.target.style.height = 'auto';
        e.target.style.height = `${Math.min(e.target.scrollHeight, 150)}px`;
    };

    return (
        <>
            <div className="ai-chat-viewport">
                <div className="ai-chat-feed">
                    {messages.length === 0 ? (
                        <div className="ai-empty-state">
                            <div className="ai-empty-badge">LOCAL OLLAMA ENGINE</div>
                            <h2 className="ai-empty-heading">What are we building today?</h2>
                            <p className="ai-empty-subtext">
                                Fast, private inference running directly on your machine.
                            </p>

                            <div className="ai-prompt-cards">
                                {STARTER_PROMPTS.map((item, idx) => (
                                    <button
                                        key={idx}
                                        type="button"
                                        className="ai-prompt-card"
                                        onClick={() => sendPrompt(item.prompt)}
                                    >
                                        <span className="ai-card-tag">{item.tag}</span>
                                        <span className="ai-card-text">{item.title}</span>
                                    </button>
                                ))}
                            </div>
                        </div>
                    ) : (
                        messages.map((msg, index) =>
                            msg.role === 'user' ? (
                                <div key={index} className="msg-user-row">
                                    <div className="msg-user-bubble">{msg.content}</div>
                                </div>
                            ) : (
                                <div key={index} className="msg-ai-row">
                                    <div className="ai-badge">AI</div>
                                    <div className="markdown-body" style={{ whiteSpace: 'pre-wrap' }}>
                                        {msg.content ||
                                            (loading && index === messages.length - 1 ? (
                                                <div className="typing-dots">
                                                    <span></span>
                                                    <span></span>
                                                    <span></span>
                                                </div>
                                            ) : (
                                                ''
                                            ))}
                                    </div>
                                </div>
                            )
                        )
                    )}
                    <div ref={bottomRef} />
                </div>
            </div>

            <div className="ai-composer-region">
                <div className="ai-composer-container">
                    <form onSubmit={handleSubmit}>
                        <div className="ai-composer-card">
                            <textarea
                                ref={textareaRef}
                                rows={1}
                                value={input}
                                onChange={handleInputResize}
                                onKeyDown={handleKeyDown}
                                placeholder={`Message local engine (${model})...`}
                                className="ai-composer-input"
                            />
                            <button
                                type="submit"
                                className={`ai-composer-submit ${loading ? 'is-streaming' : ''}`}
                                aria-label={loading ? 'Stop generating' : 'Send message'}
                                title={loading ? 'Stop generating' : 'Send message'}
                            >
                                {loading ? (
                                    <svg width="14" height="14" viewBox="0 0 24 24" fill="currentColor">
                                        <rect x="6" y="6" width="12" height="12" rx="2" />
                                    </svg>
                                ) : (
                                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
                                        <line x1="12" y1="19" x2="12" y2="5" />
                                        <polyline points="5 12 12 5 19 12" />
                                    </svg>
                                )}
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </>
    );
};

export default ChatWindow;