import { Link } from 'react-router-dom';
import curriculumData from '../../../data/curriculum-all-8-weeks.json';

const MODULES = [
    {
        week: 1,
        title: 'Chat',
        subtitle: 'Completions, streaming & history',
        accentBg: '#eef2ff',
        accentText: '#4f46e5',
        accentBorder: '#c7d2fe',
        barColor: '#4f46e5'
    },
    {
        week: 2,
        title: 'Gateway',
        subtitle: 'Multi-provider routing & rate limits',
        accentBg: '#f1f5f9',
        accentText: '#475569',
        accentBorder: '#cbd5e1',
        barColor: '#64748b'
    },
    {
        week: 3,
        title: 'RAG',
        subtitle: 'Embeddings, chunking & vector search',
        accentBg: '#ecfdf5',
        accentText: '#059669',
        accentBorder: '#a7f3d0',
        barColor: '#10b981'
    },
    {
        week: 4,
        title: 'Tools',
        subtitle: 'Function calling & JSON schemas',
        accentBg: '#f0f9ff',
        accentText: '#0284c7',
        accentBorder: '#bae6fd',
        barColor: '#0ea5e9'
    },
    {
        week: 5,
        title: 'Kernel',
        subtitle: 'Semantic Kernel & native plugins',
        accentBg: '#fffbeb',
        accentText: '#d97706',
        accentBorder: '#fde68a',
        barColor: '#f59e0b'
    },
    {
        week: 6,
        title: 'Agents',
        subtitle: 'Autonomous planning & multi-agent teams',
        accentBg: '#fef2f2',
        accentText: '#dc2626',
        accentBorder: '#fecaca',
        barColor: '#ef4444'
    },
    {
        week: 7,
        title: 'MCP',
        subtitle: 'Model Context Protocol servers',
        accentBg: '#f8fafc',
        accentText: '#0f172a',
        accentBorder: '#cbd5e1',
        barColor: '#0f172a'
    },
    {
        week: 8,
        title: 'Azure',
        subtitle: 'Cloud deployment & production hosting',
        accentBg: '#eef2ff',
        accentText: '#4f46e5',
        accentBorder: '#c7d2fe',
        barColor: '#6366f1'
    }
];

const getTrueWeekTotal = (weekNum) => {
    const weekData = curriculumData[`week${weekNum}`];
    if (!weekData?.days) return 1;

    const itemCount = weekData.days.reduce(
        (dayAcc, day) =>
            dayAcc + day.sections.reduce((secAcc, sec) => secAcc + sec.items.length, 0),
        0
    );

    return itemCount + 1; // +1 for Capstone Project
};

const calculateProgressStats = () => {
    const keys = typeof window !== 'undefined' ? Object.keys(localStorage) : [];

    const perWeek = MODULES.map((mod) => {
        const prefix = `W${mod.week}-`;
        const completedCount = keys.filter(
            (k) => k.startsWith(prefix) && localStorage.getItem(k) === 'true'
        ).length;

        const denom = getTrueWeekTotal(mod.week);
        const percent = denom > 0 ? Math.min(100, Math.round((completedCount / denom) * 100)) : 0;

        return { ...mod, completedCount, denom, percent, isDone: percent === 100 };
    });

    const totals = perWeek.reduce(
        (acc, item) => ({
            completed: acc.completed + item.completedCount,
            items: acc.items + item.denom
        }),
        { completed: 0, items: 0 }
    );

    const overallPercent = totals.items > 0 ? Math.round((totals.completed / totals.items) * 100) : 0;
    return { perWeek, overallPercent };
};

const HomePage = () => {
    const { perWeek, overallPercent } = calculateProgressStats();

    return (
        <div className="home-dashboard">
            <div className="home-hero">
                <span className="modern-eyebrow">Interactive Engineering Hub</span>
                <h1 className="modern-title">Learn AI Curriculum</h1>
                <p className="modern-subtitle">Master production-ready AI development week by week.</p>
            </div>

            <div className="overall-progress-wrapper">
                <div className="modern-card overall-progress-card">
                    <div className="progress-meta-row">
                        <span className="progress-meta-label">Overall Course Completion</span>
                        <span className="progress-meta-sub">8 Weeks</span>
                    </div>
                    <div className="modern-progress-track" style={{ height: '12px' }}>
                        <div
                            className="modern-progress-fill"
                            style={{
                                width: `${overallPercent}%`,
                                backgroundColor: '#10b981'
                            }}
                        >
                            {overallPercent > 8 ? `${overallPercent}%` : ''}
                        </div>
                    </div>
                    <p className="progress-helper-text">
                        Tracked dynamically across all 8 specialized modules.
                    </p>
                </div>
            </div>

            <div className="modules-grid">
                {perWeek.map((mod) => (
                    <Link
                        key={mod.week}
                        to={`/curriculum?week=${mod.week}`}
                        className="module-tile-link"
                    >
                        <div className="modern-card modern-card-hover module-tile-card">
                            <div>
                                <div className="module-tile-top">
                                    <span
                                        className="week-pill-badge"
                                        style={{
                                            backgroundColor: mod.accentBg,
                                            color: mod.accentText,
                                            borderColor: mod.accentBorder
                                        }}
                                    >
                                        Week {mod.week}
                                    </span>

                                    {mod.isDone && (
                                        <span className="done-pill-badge">Done</span>
                                    )}
                                </div>

                                <h3 className="module-tile-title">{mod.title}</h3>
                                <p className="module-tile-subtitle">{mod.subtitle}</p>
                            </div>

                            <div className="module-tile-footer">
                                <div className="modern-progress-track" style={{ height: '6px' }}>
                                    <div
                                        className="modern-progress-fill"
                                        style={{
                                            width: `${mod.percent}%`,
                                            backgroundColor: mod.barColor
                                        }}
                                    />
                                </div>
                                <div className="module-tile-stats">
                                    <span className="module-percent-text">{mod.percent}% ready</span>
                                    <span className="module-explore-link" style={{ color: mod.accentText }}>
                                        Explore &rarr;
                                    </span>
                                </div>
                            </div>
                        </div>
                    </Link>
                ))}
            </div>
        </div>
    );
};

export default HomePage;