import { useState, useMemo } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import curriculumData from '../../../data/curriculum-all-8-weeks.json';

const PROJECT_MAP = {
    1: {
        title: 'Capstone Project: AI Chat Workspace',
        description: 'Test your streaming chat completions, system prompts, and session memory live.',
        route: '/chat',
        buttonText: 'Open AI Chat',
        badge: 'AI'
    },
    2: {
        title: 'Capstone Project: Multi-Model AI Gateway',
        description: 'Benchmark latency and route prompts across local and cloud LLM providers.',
        route: '/gateway',
        buttonText: 'Open AI Gateway',
        badge: 'GW'
    },
    3: {
        title: 'Capstone Project: Knowledge Base RAG',
        description: 'Upload a PDF, generate vector embeddings, and run semantic Q&A searches.',
        route: '/rag',
        buttonText: 'Open RAG Assistant',
        badge: 'RAG'
    },
    4: {
        title: 'Capstone Project: Function Calling & Tools',
        description: 'Invoke native C# methods and inspect JSON schema reflection pipelines.',
        route: '/tools',
        buttonText: 'Open AI Tools',
        badge: 'TL'
    },
    5: {
        title: 'Capstone Project: Semantic Kernel Plugins',
        description: 'Orchestrate kernel plugins and prompt templates inside your chat workspace.',
        route: '/kernel',
        buttonText: 'Open Semantic Kernel',
        badge: 'SK'
    },
    6: {
        title: 'Capstone Project: Autonomous AI Agents',
        description: 'Decompose complex goals into multi-step plans and inspect reasoning traces.',
        route: '/agent',
        buttonText: 'Open AI Agents',
        badge: 'AG'
    },
    7: {
        title: 'Capstone Project: MCP Tool Server Runner',
        description: 'Dispatch structured JSON-RPC payloads to your Model Context Protocol server.',
        route: '/mcp',
        buttonText: 'Open MCP Panel',
        badge: 'MCP'
    },
    8: {
        title: 'Capstone Project: Full-Stack Curriculum Hub',
        description: 'Review your completed end-to-end LearnAI modules and deployment readiness.',
        route: '/',
        buttonText: 'Go to Home Hub',
        badge: 'AZ'
    }
};

const buildStorageKey = (weekNum, dayNum, sectionTitle, label) =>
    `W${weekNum}-${dayNum}-${sectionTitle}-${label}`.replace(/[ ?!.:→]/g, '');

const loadInitialCheckedState = () => {
    if (typeof window === 'undefined') return {};
    const state = {};
    for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && key.startsWith('W') && localStorage.getItem(key) === 'true') {
            state[key] = true;
        }
    }
    return state;
};

const Curriculum = () => {
    const [searchParams] = useSearchParams();
    const initialWeek = Number(searchParams.get('week')) || 1;
    const activeWeek = initialWeek >= 1 && initialWeek <= 8 ? initialWeek : 1;

    const [openDays, setOpenDays] = useState({ [`${activeWeek}-0`]: true });
    const [checkedMap, setCheckedMap] = useState(loadInitialCheckedState);
    const [activeModal, setActiveModal] = useState(null);

    const weekKey = `week${activeWeek}`;
    const currentWeekData = curriculumData[weekKey] || { title: `Week ${activeWeek}`, days: [] };
    const project = PROJECT_MAP[activeWeek] || PROJECT_MAP[1];
    const projectStorageKey = `W${activeWeek}-CapstoneProject`;

    const toggleDayAccordion = (dayIndex) => {
        const key = `${activeWeek}-${dayIndex}`;
        setOpenDays((prev) => ({ ...prev, [key]: !prev[key] }));
    };

    const setItemChecked = (storageKey, isChecked) => {
        localStorage.setItem(storageKey, isChecked ? 'true' : 'false');
        setCheckedMap((prev) => ({ ...prev, [storageKey]: isChecked }));
    };

    const handleOpenAnswerModal = (e, label, answer, storageKey) => {
        e.preventDefault();
        setActiveModal({ title: label, answer, storageKey });
    };

    const handleCloseModal = () => {
        if (activeModal?.storageKey) {
            setItemChecked(activeModal.storageKey, true);
        }
        setActiveModal(null);
    };

    const handleResetWeek = () => {
        const prefix = `W${activeWeek}-`;
        Object.keys(localStorage).forEach((k) => {
            if (k.startsWith(prefix)) {
                localStorage.removeItem(k);
            }
        });
        setCheckedMap((prev) => {
            const next = { ...prev };
            Object.keys(next).forEach((k) => {
                if (k.startsWith(prefix)) delete next[k];
            });
            return next;
        });
    };

    const { dayStats, modulePercent } = useMemo(() => {
        const stats = currentWeekData.days.map((day) => {
            const { dayTotal, dayDone } = day.sections.reduce(
                (secAcc, sec) => {
                    const doneInSec = sec.items.filter((item) => {
                        const key = buildStorageKey(activeWeek, day.dayNum, sec.title, item.label);
                        return !!checkedMap[key];
                    }).length;

                    return {
                        dayTotal: secAcc.dayTotal + sec.items.length,
                        dayDone: secAcc.dayDone + doneInSec
                    };
                },
                { dayTotal: 0, dayDone: 0 }
            );

            const percent = dayTotal > 0 ? Math.round((dayDone / dayTotal) * 100) : 0;
            return { dayTotal, dayDone, percent };
        });

        const totals = stats.reduce(
            (acc, day) => ({
                total: acc.total + day.dayTotal,
                done: acc.done + day.dayDone
            }),
            { total: 1, done: checkedMap[projectStorageKey] ? 1 : 0 }
        );

        const overall = totals.total > 0 ? Math.round((totals.done / totals.total) * 100) : 0;
        return { dayStats: stats, modulePercent: overall };
    }, [activeWeek, currentWeekData, checkedMap, projectStorageKey]);

    return (
        <div className="curriculum-page">
            <div className="modern-page-header">
                <Link to="/" className="back-pill-btn">
                    <span>&larr;</span>
                    <span>Back to Curriculum</span>
                </Link>

                <div>
                    <span className="modern-eyebrow">Module {String(activeWeek).padStart(2, '0')}</span>
                    <h1 className="modern-title" style={{ marginBottom: 0 }}>
                        {currentWeekData.title} Checklist
                    </h1>
                </div>
            </div>

            <div className="curriculum-grid">
                <div className="curriculum-main-col">
                    {currentWeekData.days.map((day, dayIndex) => {
                        const isOpen = !!openDays[`${activeWeek}-${dayIndex}`];
                        const stat = dayStats[dayIndex] || { percent: 0 };

                        return (
                            <div key={day.dayNum} className="modern-card day-accordion-card">
                                <button
                                    type="button"
                                    className="day-accordion-header"
                                    onClick={() => toggleDayAccordion(dayIndex)}
                                    aria-expanded={isOpen}
                                >
                                    <div className="day-header-left">
                                        <span className="week-pill-badge day-num-pill">{day.dayNum}</span>
                                        <span className="day-title-text">{day.dayTitle}</span>
                                    </div>

                                    <div className="day-header-right">
                                        <div className="modern-progress-track day-mini-track">
                                            <div
                                                className="modern-progress-fill"
                                                style={{ width: `${stat.percent}%`, backgroundColor: '#10b981' }}
                                            />
                                        </div>
                                        <span className="day-percent-label">{stat.percent}%</span>
                                        <span className={`accordion-chevron ${isOpen ? 'is-open' : ''}`}>&#9662;</span>
                                    </div>
                                </button>

                                {isOpen && (
                                    <div className="day-accordion-body">
                                        {day.sections.map((sec) => (
                                            <div key={sec.title} className="checklist-section-block">
                                                <div className={`checklist-section-heading ${sec.textColor || ''}`}>
                                                    <span>{sec.icon}</span>
                                                    <span>{sec.title}</span>
                                                </div>

                                                <div className="checklist-items-stack">
                                                    {sec.items.map((item) => {
                                                        const storageKey = buildStorageKey(
                                                            activeWeek,
                                                            day.dayNum,
                                                            sec.title,
                                                            item.label
                                                        );
                                                        const isChecked = !!checkedMap[storageKey];

                                                        return (
                                                            <div
                                                                key={storageKey}
                                                                className={`checklist-item-row ${isChecked ? 'is-completed' : ''}`}
                                                            >
                                                                {item.answer ? (
                                                                    <>
                                                                        <input
                                                                            type="checkbox"
                                                                            className="checklist-checkbox"
                                                                            checked={isChecked}
                                                                            disabled
                                                                            readOnly
                                                                        />
                                                                        <a
                                                                            href="#read-answer"
                                                                            className="checklist-answer-link"
                                                                            onClick={(e) =>
                                                                                handleOpenAnswerModal(
                                                                                    e,
                                                                                    item.label,
                                                                                    item.answer,
                                                                                    storageKey
                                                                                )
                                                                            }
                                                                        >
                                                                            <span className="checklist-label-text">{item.label}</span>
                                                                            <span className="read-answer-badge">Read Answer</span>
                                                                        </a>
                                                                    </>
                                                                ) : (
                                                                    <label className="checklist-standard-label">
                                                                        <input
                                                                            type="checkbox"
                                                                            className="checklist-checkbox"
                                                                            checked={isChecked}
                                                                            onChange={(e) =>
                                                                                setItemChecked(storageKey, e.target.checked)
                                                                            }
                                                                        />
                                                                        <span className="checklist-label-text">{item.label}</span>
                                                                    </label>
                                                                )}
                                                            </div>
                                                        );
                                                    })}
                                                </div>
                                            </div>
                                        ))}
                                    </div>
                                )}
                            </div>
                        );
                    })}
                    <div className="modern-card capstone-project-card">
                        <div className="capstone-card-inner">
                            <div className="capstone-left-group">
                                <div className="brand-logo capstone-badge">{project.badge}</div>
                                <div className="capstone-text-col">
                                    <span className="modern-eyebrow" style={{ marginBottom: '6px' }}>
                                        Hands-On Lab &bull; Week {activeWeek}
                                    </span>
                                    <h4 className="capstone-title">{project.title}</h4>
                                    <p className="capstone-desc">{project.description}</p>

                                    <label className="capstone-check-label">
                                        <input
                                            type="checkbox"
                                            className="checklist-checkbox"
                                            checked={!!checkedMap[projectStorageKey]}
                                            onChange={(e) => setItemChecked(projectStorageKey, e.target.checked)}
                                        />
                                        <span>Mark Project Completed</span>
                                    </label>
                                </div>
                            </div>

                            <Link to={project.route} className="btn-modern-primary capstone-cta">
                                {project.buttonText} &rarr;
                            </Link>
                        </div>
                    </div>
                </div>

                <aside className="curriculum-sidebar-col">
                    <div className="modern-card module-progress-card">
                        <h3 className="progress-meta-label" style={{ marginBottom: '12px' }}>
                            Module Progress
                        </h3>

                        <div className="module-percent-hero">
                            <span className="module-percent-big">{modulePercent}%</span>
                            <span className="module-percent-sub">completed</span>
                        </div>

                        <div className="modern-progress-track" style={{ height: '10px', marginBottom: '20px' }}>
                            <div
                                className="modern-progress-fill"
                                style={{ width: `${modulePercent}%`, backgroundColor: '#10b981' }}
                            />
                        </div>

                        <div className="sync-info-box">
                            <span className="sync-info-icon">&#9432;</span>
                            <p>Your progress is synced continuously with your local browser storage.</p>
                        </div>

                        <button type="button" className="btn-reset-progress" onClick={handleResetWeek}>
                            Reset Progress Records
                        </button>
                    </div>
                </aside>
            </div>

            {activeModal && (
                <div className="custom-modal-backdrop" onClick={handleCloseModal}>
                    <div className="custom-modal-dialog" onClick={(e) => e.stopPropagation()}>
                        <div className="custom-modal-header">
                            <h5 className="custom-modal-title">{activeModal.title}</h5>
                            <button
                                type="button"
                                className="custom-modal-close"
                                onClick={handleCloseModal}
                                aria-label="Close"
                            >
                                &times;
                            </button>
                        </div>

                        <div
                            className="custom-modal-body"
                            dangerouslySetInnerHTML={{ __html: activeModal.answer }}
                        />

                        <div className="custom-modal-footer">
                            <button type="button" className="btn-modern-primary" onClick={handleCloseModal}>
                                Mark as Read
                            </button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
};

export default Curriculum;