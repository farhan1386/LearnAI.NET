import apiService from '../../../Common/apiService';

const ragService = {
    uploadPdf: (file) => {
        const formData = new FormData();
        formData.append('file', file);

        return apiService.post('/rag/upload', formData, {
            headers: {
                'Content-Type': 'multipart/form-data'
            },
            timeout: 60000
        });
    },

    query: (prompt) => {
        return apiService.get('/rag/query', {
            params: { prompt },
            timeout: 60000
        });
    }
};

export default ragService;
