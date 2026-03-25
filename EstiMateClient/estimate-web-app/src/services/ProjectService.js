import api from '../utils/axiosConfig'; // import Axios instance

// API endpoint for projects
const PROJECT_API_URL = '/Projects'; 

const calculateDeadline = (days) => {
    if (days <= 0 || isNaN(days)) return null;
    
    const date = new Date();
    date.setDate(date.getDate() + days); //add days
    
    // Return ISO string in UTC format
    return date.toISOString(); 
};

export const ProjectService = {
    
    async getAll() {
        try {
            // call GET /api/Projects
            const response = await api.get(PROJECT_API_URL);
            
            // Axios automatically parses JSON, data is in response.data
            return response.data;
        } catch (error) {
            // error handling
            console.error("Error getting projects:", error);
            // rethrow the error for further handling
            throw error; 
        }
    },

    async getById(id) {
        if (!id) throw new Error("ID проєкту не вказано.");
        try {
            // call GET /api/Projects/{id}
            const response = await api.get(`${PROJECT_API_URL}/${id}`);
            return response.data;
        } catch (error) {
            console.error(`Помилка при отриманні проєкту ID ${id}:`, error);
            throw error; 
        }
    },

    async create(data) {
        // duration handler (estimatedDeadlineDays -> estimatedDeadline: ISO string)
        const deadlineISO = calculateDeadline(data.estimatedDeadlineDays);

        // validation before sending
        const creationDto = {
            title: data.title,
            description: data.description,
            initialBudget: data.initialBudget,
            estimatedDeadline: deadlineISO,
            buyerId: 1, 
        };

        try {
            // call POST /api/Projects
            const response = await api.post(PROJECT_API_URL, creationDto);
            
            return response.data; // return created project data
        } catch (error) {
            console.error("Error creating project:", error);
            // Rethrow with meaningful message
            throw new Error(error.response?.data?.message || error.message); 
        }
        
    },

    async remove(id) {
        if (!id) throw new Error("Project ID is missing.");
        try {
            // call DELETE /api/Projects/{id}
            await api.delete(`${PROJECT_API_URL}/${id}`);
            // successful deletion returns no content
        } catch (error) {
            console.error(`Error removing project with ID ${id}:`, error);
            throw error; 
        }
    },


    async update(id, data) {
        if (!id) throw new Error("Project ID is missing.");

        // duration handler 
        // Convert estimatedDeadlineDays to estimatedDeadline ISO string
        const deadlineISO = data.estimatedDeadlineDays 
            ? calculateDeadline(data.estimatedDeadlineDays) 
            : data.estimatedDeadline;

        // prepare update DTO for API
        const updateDto = {
            title: data.title,
            description: data.description,
            initialBudget: data.initialBudget,
            estimatedDeadline: deadlineISO,
            buyerId: data.buyerId || 1, // default buyerId if not provided
        };

        try {
            // call PUT /api/Projects/{id}
            const response = await api.put(`${PROJECT_API_URL}/${id}`, updateDto);
            return response.data; // return updated project data
        } catch (error) {
            console.error(`Error updating project ID ${id}:`, error);
            throw new Error(error.response?.data || "Could not update project.");
        }
    },

    async updateStatus(projectId, newStatus) {
        if (!projectId || !newStatus) throw new Error("Project ID or status not provided.");
        try {
            // call PUT /api/Projects/{id}/status
            const url = `${PROJECT_API_URL}/${projectId}/status`;

            // Axios uses [FromBody], 
            // but we pass a raw string, so we wrap it in JSON.
            await api.put(url, JSON.stringify(newStatus), {
                headers: {
                    'Content-Type': 'application/json'
                }
            });

            // If API is successful, it returns 204 No Content
        } catch (error) {
            console.error(`Error updating project status for ID ${projectId}:`, error);
            throw error;
        }
    }
};