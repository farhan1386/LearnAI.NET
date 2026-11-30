import { useState } from 'react';
import agentService from '../Services/agentService';

const STARTER_GOALS = [
    { tag: 'Compliance', text: 'Write a compliance report on solar energy telemetry data' },
    { tag: 'Architecture', text: 'Design a multi-tenant caching strategy for ASP.NET Core' }
];

const AgentWindow = ({ engine }) => {
    const [goalInput, setGoalInput] = useState('');
    const [loading, setLoading] = useState(false);
    const [logs, setLogs] = useState([]);
    const [currentState, setCurrentState] = useState(null);

    const handleRunGoal = async (e, overrideGoal = null) => {
        if (e) e.preventDefault();
        const rawGoal = overrideGoal ?? goalInput;
        if (!rawGoal.trim() || loading) return;

        const currentGoal = rawGoal.trim();
        setGoalInput('');
        setLoading(true);
        setCurrentState(null);
        setLogs([`[System]: Dispatched goal directive via ${engine} -> "${currentGoal}"`]);

        try {
            const data = await agentService.executeGoal(currentGoal);

            const normalizedData = {
                ...data,
                status: data?.status ?? data?.Status ?? 'Completed',
                executionPlan: data?.executionPlan ?? data?.ExecutionPlan ?? null,
                steps: data?.steps ?? data?.Steps ?? [],
                isComplete: data?.isComplete ?? data?.IsComplete ?? true,
                finalAnswer:
                    data?.finalAnswer ??
                    data?.FinalAnswer ??
                    data?.result ??
                    data?.Result ??
                    data?.output ??
                    data?.Output ??
                    ''
            };

            setCurrentState(normalizedData);
            setLogs((prev) => [
                ...prev,
                `[Orchestrator]: Pipeline complete. Status: ${normalizedData.status}`
            ]);
        } catch (error) {
            const errMessage =
                error.message ||
                error.originalError?.response?.data ||
                'Server communication breakdown';
            setLogs((prev) => [...prev, `[Error]: Process iteration failed -> ${errMessage}`]);
            setCurrentState({ status: 'Failed', steps: [] });
        } finally {
            setLoading(false);
        }
    };

    const tasks =
        currentState?.executionPlan?.tasks ??
        currentState?.ExecutionPlan?.Tasks ??
        [];
    const steps = currentState?.steps ?? currentState?.Steps ?? [];
    const isComplete = currentState?.isComplete ?? currentState?.IsComplete ?? false;
    const finalAnswer = currentState?.finalAnswer ?? currentState?.FinalAnswer ?? '';

    return (
        <div className="agent-window-stack">
            <div className="modern-card agent-command-card">
                <form onSubmit={handleRunGoal} className="agent-command-form">
                    <input
                        type="text"
                        value={goalInput}
                        onChange={(e) => setGoalInput(e.target.value)}
                        placeholder="Enter a complex goal (e.g., Write a compliance report on solar data)..."
                        disabled={loading}
                        className="modern-input agent-goal-input"
                    />
                    <button type="submit" disabled={loading} className="btn-modern-primary agent-run-btn">
                        {loading ? 'Running Agent...' : 'Run Agent'}
                    </button>
                </form>
            </div>

            {loading && (
                <div className="modern-terminal agent-live-logs">
                    {logs.map((log, i) => (
                        <div key={i} className="agent-log-line">{log}</div>
                    ))}
                    <div className="agent-log-pulse">
                        <span className="typing-dots"><span></span><span></span><span></span></span>
                        <span>Processing orchestration loops...</span>
                    </div>
                </div>
            )}

            {(tasks.length > 0 || steps.length > 0) && (
                <div className="agent-results-grid">
                    <div className="modern-card agent-panel-card">
                        <div className="modern-card-header">
                            <span>Strategic Execution Roadmap</span>
                            <span className="week-pill-badge day-num-pill">{tasks.length} Tasks</span>
                        </div>
                        <div className="agent-panel-body">
                            {tasks.map((task, index) => {
                                const isTaskDone = task.isCompleted ?? task.IsCompleted ?? false;
                                const targetAgent = task.targetAgent ?? task.TargetAgent ?? 'Worker Agent';
                                const description = task.description ?? task.Description ?? '';
                                const summary = task.outputSummary ?? task.OutputSummary ?? '';

                                return (
                                    <div
                                        key={index}
                                        className={`agent-task-item ${isTaskDone ? 'is-done' : ''}`}
                                    >
                                        <div className="agent-task-header">
                                            <span className="agent-task-title">{targetAgent}</span>
                                            <span className={`agent-task-badge ${isTaskDone ? 'done' : 'pending'}`}>
                                                {isTaskDone ? 'Done' : 'Pending'}
                                            </span>
                                        </div>
                                        <p className="agent-task-desc">{description}</p>
                                        {summary && (
                                            <div className="agent-task-summary">{summary}</div>
                                        )}
                                    </div>
                                );
                            })}
                        </div>
                    </div>

                    <div className="modern-card agent-panel-card">
                        <div className="modern-card-header">
                            <span>Execution Traces &amp; Reasoning Monologue</span>
                            <span className="ai-status-dot"></span>
                        </div>
                        <div className="agent-panel-body">
                            <div className="modern-terminal agent-traces-terminal">
                                {steps.map((step, index) => {
                                    const timestamp = step.timestamp ?? step.Timestamp ?? '';
                                    const stepId = step.id ?? step.Id ?? index + 1;
                                    const thought = step.thought ?? step.Thought ?? '';
                                    const action = step.action ?? step.Action ?? '';
                                    const observation = step.observation ?? step.Observation ?? '';

                                    return (
                                        <div key={index} className="agent-trace-block">
                                            <div className="trace-meta">
                                                [{timestamp}] Step ID: {stepId}
                                            </div>
                                            <div className="trace-label trace-thought">Thought:</div>
                                            <div className="trace-content">{thought}</div>

                                            <div className="trace-label trace-action">Action:</div>
                                            <div className="trace-content trace-action-val">{action}</div>

                                            <div className="trace-label trace-obs">Observation:</div>
                                            <div className="trace-content trace-obs-val">{observation}</div>
                                        </div>
                                    );
                                })}
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {!loading && tasks.length === 0 && steps.length === 0 && !finalAnswer && (
                <div className="modern-card agent-empty-card">
                    <div className="ai-empty-badge">MULTI-AGENT ORCHESTRATOR</div>
                    <h2 className="ai-empty-heading">Deploy Autonomous Worker Nodes</h2>
                    <p className="ai-empty-subtext">
                        Enter a goal above or pick a sample directive to watch agents plan, execute tools, and synthesize results.
                    </p>

                    <div className="ai-prompt-cards" style={{ maxWidth: '680px', margin: '0 auto' }}>
                        {STARTER_GOALS.map((item, idx) => (
                            <button
                                key={idx}
                                type="button"
                                className="ai-prompt-card"
                                onClick={() => handleRunGoal(null, item.text)}
                            >
                                <span className="ai-card-tag">{item.tag}</span>
                                <span className="ai-card-text">{item.text}</span>
                            </button>
                        ))}
                    </div>
                </div>
            )}

            {isComplete && finalAnswer && (
                <div className="modern-card agent-final-card">
                    <div className="agent-final-header">
                        <span>Final Answer Output Artifact</span>
                        <span className="done-pill-badge">Completed</span>
                    </div>
                    <div className="agent-final-body">{finalAnswer}</div>
                </div>
            )}
        </div>
    );
};

export default AgentWindow;