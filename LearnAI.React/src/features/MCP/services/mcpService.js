import apiService from '../../../Common/apiService';

const mcpService = {
    getAvailableTools: () => apiService.get('/mcp/tools'),

    executeTool: ({ serverName, toolName, arguments: args }) => {
        return apiService.post('/mcp/tools/execute', args, {
            params: { serverName, toolName },
            timeout: 60000
        });
    }
};

export default mcpService;
