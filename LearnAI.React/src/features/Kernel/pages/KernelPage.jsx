import KernelWindow from '../components/KernelWindow';

const KernelPage = () => {
    return (
        <div className="tools-workspace-page">
            <div className="modern-page-header">
                <span className="modern-eyebrow">Microsoft Semantic Kernel</span>
                <h1 className="modern-title">Kernel Orchestration &amp; Memory</h1>
                <p className="modern-subtitle">
                    Execute multi-step auto-function plans, conditional state workflows, and vector memory lookups.
                </p>
            </div>

            <KernelWindow />
        </div>
    );
};

export default KernelPage;
