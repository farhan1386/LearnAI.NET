import { useState, useEffect, useRef } from 'react';
import { NavLink, Link, useLocation } from 'react-router-dom';
import AppRoutes from '../app/routes/AppRoutes.jsx';
import './App.css';

const LAB_ITEMS = [
    {
        to: '/chat',
        title: 'AI Chat',
        desc: 'Streaming completions & system prompts',
        color: '#4f46e5',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z" />
            </svg>
        )
    },
    {
        to: '/gateway',
        title: 'AI Gateway',
        desc: 'Multi-provider routing & benchmarks',
        color: '#6366f1',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <rect x="2" y="2" width="20" height="8" rx="2" />
                <rect x="2" y="14" width="20" height="8" rx="2" />
                <line x1="6" y1="6" x2="6.01" y2="6" />
                <line x1="6" y1="18" x2="6.01" y2="18" />
            </svg>
        )
    },
    {
        to: '/rag',
        title: 'RAG Assistant',
        desc: 'PDF embeddings & semantic search',
        color: '#10b981',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20" />
                <path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z" />
            </svg>
        )
    },
    {
        to: '/tools',
        title: 'AI Tools',
        desc: 'Function calling & JSON schemas',
        color: '#0ea5e9',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <path d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z" />
            </svg>
        )
    },
    {
        to: '/kernel',
        title: 'Semantic Kernel',
        desc: 'Native plugins & orchestration pipelines',
        color: '#f59e0b',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <circle cx="12" cy="12" r="10" />
                <polyline points="12 6 12 12 16 14" />
            </svg>
        )
    },
    {
        to: '/agent',
        title: 'AI Agents',
        desc: 'Autonomous planning & traces',
        color: '#ef4444',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <polygon points="13 2 3 14 12 14 11 22 21 10 12 10 13 2" />
            </svg>
        )
    },
    {
        to: '/mcp',
        title: 'MCP Runner',
        desc: 'Model Context Protocol server tools',
        color: '#0f172a',
        icon: (
            <svg viewBox="0 0 24 24" width="16" height="16" stroke="currentColor" strokeWidth="2" fill="none">
                <path d="M18.36 6.64a9 9 0 1 1-12.73 0" />
                <line x1="12" y1="2" x2="12" y2="12" />
            </svg>
        )
    }
];

function App() {
    const [openDropdownPath, setOpenDropdownPath] = useState(null);
    const [openMobilePath, setOpenMobilePath] = useState(null);
    const dropdownRef = useRef(null);
    const location = useLocation();

    const dropdownOpen = openDropdownPath === location.pathname;
    const mobileMenuOpen = openMobilePath === location.pathname;
    const isLabActive = LAB_ITEMS.some((item) => location.pathname.startsWith(item.to));

    useEffect(() => {
        const handleClickOutside = (e) => {
            if (dropdownRef.current && !dropdownRef.current.contains(e.target)) {
                setOpenDropdownPath(null);
            }
        };
        document.addEventListener('mousedown', handleClickOutside);
        return () => document.removeEventListener('mousedown', handleClickOutside);
    }, []);

    return (
        <div className="app-body">
            <header className="app-header">
                <nav className="navbar-inner container-xl">
                    <Link to="/" className="app-brand">
                        <span className="brand-logo">AI</span>
                        <span>LearnAI</span>
                    </Link>

                    <button
                        type="button"
                        className="mobile-toggler"
                        onClick={() => setOpenMobilePath(mobileMenuOpen ? null : location.pathname)}
                        aria-label="Toggle navigation"
                    >
                        <svg viewBox="0 0 24 24" width="20" height="20" stroke="currentColor" strokeWidth="2" fill="none">
                            {mobileMenuOpen ? (
                                <path d="M18 6L6 18M6 6l12 12" />
                            ) : (
                                <path d="M3 12h18M3 6h18M3 18h18" />
                            )}
                        </svg>
                    </button>

                    <div className={`navbar-collapse-area ${mobileMenuOpen ? 'is-open' : ''}`}>
                        <ul className="app-nav-list">
                            <li>
                                <NavLink to="/" end className="nav-link-pill">
                                    Home
                                </NavLink>
                            </li>
                            <li>
                                <NavLink to="/curriculum" className="nav-link-pill">
                                    Curriculum
                                </NavLink>
                            </li>

                            <li className="nav-dropdown" ref={dropdownRef}>
                                <button
                                    type="button"
                                    className={`nav-link-pill dropdown-trigger ${isLabActive ? 'active' : ''}`}
                                    onClick={() => setOpenDropdownPath(dropdownOpen ? null : location.pathname)}
                                    aria-expanded={dropdownOpen}
                                >
                                    <span>AI Labs</span>
                                    <svg
                                        viewBox="0 0 24 24"
                                        width="14"
                                        height="14"
                                        stroke="currentColor"
                                        strokeWidth="2.2"
                                        fill="none"
                                        style={{
                                            transform: dropdownOpen ? 'rotate(180deg)' : 'rotate(0deg)',
                                            transition: 'transform 0.15s ease'
                                        }}
                                    >
                                        <polyline points="6 9 12 15 18 9" />
                                    </svg>
                                </button>

                                {dropdownOpen && (
                                    <div className="labs-dropdown-menu">
                                        {LAB_ITEMS.map((item) => (
                                            <NavLink
                                                key={item.to}
                                                to={item.to}
                                                className="labs-dropdown-item"
                                            >
                                                <span className="labs-item-icon" style={{ color: item.color }}>
                                                    {item.icon}
                                                </span>
                                                <div>
                                                    <div className="labs-item-title">{item.title}</div>
                                                    <div className="labs-item-desc">{item.desc}</div>
                                                </div>
                                            </NavLink>
                                        ))}
                                    </div>
                                )}
                            </li>
                        </ul>

                        <div className="navbar-right">
                            <Link to="/gateway" className="env-badge" title="Configure AI Providers">
                                <span className="ai-status-dot"></span>
                                <span>Local Engine</span>
                            </Link>
                        </div>
                    </div>
                </nav>
            </header>

            <main className="app-main container-xl">
                <AppRoutes />
            </main>

            <footer className="app-footer">
                <div className="container-xl footer-inner">
                    <span>&copy; 2026 LearnAI.Web</span>
                    <Link to="/privacy" style={{ color: 'inherit', textDecoration: 'none' }}>
                        Privacy Policy
                    </Link>
                </div>
            </footer>
        </div>
    );
}

export default App;
