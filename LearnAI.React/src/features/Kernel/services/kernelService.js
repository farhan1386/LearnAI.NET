import apiService from '../../../Common/apiService';

const kernelService = {
    executePlan: (goal) => {
        return apiService.post('/kernel/plan', { goal }, { timeout: 60000 });
    },

    runWorkflow: (input, initialState = 'Start') => {
        return apiService.post('/kernel/workflow', { input, initialState }, { timeout: 60000 });
    },

    saveMemory: (content, description = '') => {
        return apiService.post('/kernel/memory', { content, description }, { timeout: 60000 });
    },

    searchMemory: (query, maxResults = 3) => {
        return apiService.get('/kernel/memory/search', {
            params: { query, maxResults },
            timeout: 60000
        });
    },

    getPlugins: () => {
        return apiService.get('/kernel/plugins');
    }
};

export default kernelService;
