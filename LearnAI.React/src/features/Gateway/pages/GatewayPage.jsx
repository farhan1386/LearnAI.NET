import GatewayWindow from '../components/GatewayWindow';

const GatewayPage = () => {
    return (
        <div className="gateway-workspace-page">
            <div className="modern-page-header">
                <span className="modern-eyebrow">Multi-Model Routing</span>
                <h1 className="modern-title">AI Gateway &amp; Benchmarking</h1>
                <p className="modern-subtitle">
                    Evaluate cross-provider latency or test single inference endpoints directly.
                </p>
            </div>

            <GatewayWindow />
        </div>
    );
};

export default GatewayPage;
