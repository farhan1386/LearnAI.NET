import apiService from '../../../Common/apiService';

const toolsService = {
    executeTool: (prompt, selectionMode = 0, targetToolName = null) => {
        return apiService.post(
            '/tools/execute',
            {
                prompt,
                selectionMode: Number(selectionMode),
                targetToolName: targetToolName?.trim() || null
            },
            { timeout: 60000 }
        );
    }
};

export default toolsService;
