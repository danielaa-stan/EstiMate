import React, { createContext, useContext, useState, useEffect, useCallback } from 'react';
import { ProjectService } from '../services/ProjectService';

const ProjectContext = createContext();

// hook for consuming the context
export const useProjects = () => useContext(ProjectContext);

export const ProjectProvider = ({ children }) => {
    const [projects, setProjects] = useState([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState(null);

    // Function to fetch projects
    const refreshProjects = useCallback(async () => {
        setIsLoading(true);
        try {
            const data = await ProjectService.getAll();
            setProjects(data);
            setError(null);
        } catch (err) {
            setError("Failed to load projects from Context");
        } finally {
            setIsLoading(false);
        }
    }, []);

    // Initial fetch
    useEffect(() => {
        refreshProjects();
    }, [refreshProjects]);

    const contextValue = {
        projects,
        isLoading,
        error,
        refreshProjects, // expose refresh function
    };

    return (
        <ProjectContext.Provider value={contextValue}>
            {children}
        </ProjectContext.Provider>
    );
};