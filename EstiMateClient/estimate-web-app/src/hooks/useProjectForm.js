import { useState } from 'react';
import { ProjectService } from '../services/ProjectService.js'; 

const DEFAULT_EMPTY_FORM = {
    title: '',
    description: '',
    initialBudget: '',
    estimatedDeadlineDays: '',
};

export const useProjectForm = ({ onSuccess, onClose, initialData }) => {
    const isEditMode = !!initialData;

    const [formData, setFormData] = useState(() => {
        if (isEditMode) {
            return {
                ...initialData,
                // check 
                initialBudget: initialData.initialBudget?.toString() || '',
                estimatedDeadlineDays: '0', 
            };
        }
        return DEFAULT_EMPTY_FORM;
    });

    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState(null);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const validate = () => {
        const errors = [];
        
        // headers validation
        if (!formData.title || formData.title.trim().length < 5) {
            errors.push("Title must be at least 5 characters long.");
        }
        
        // description validation
        if (!formData.description || formData.description.trim().length < 20) {
            errors.push("Description must be at least 20 characters long.");
        }

        // budget validation
        const budget = parseFloat(formData.initialBudget);
        if (isNaN(budget) || budget <= 0) {
            errors.push("Budget must be a positive number.");
        }

        // 4duration validation
        const deadline = parseInt(formData.estimatedDeadlineDays, 10);
        if (isNaN(deadline) || deadline <= 0) {
            errors.push("Duration must be a positive whole number.");
        }

        if (errors.length > 0) {
            setError(errors.join(' '));
            return false;
        }

        setError(null);
        return true;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        
        if (!validate()) {
            return;
        }

        setIsSaving(true);

        // prepare data for API
        const projectData = {
            title: formData.title.trim(),
            description: formData.description.trim(),
            initialBudget: parseFloat(formData.initialBudget),
            estimatedDeadlineDays: parseInt(formData.estimatedDeadlineDays, 10),
            buyerId: formData.buyerId || 1, // default buyerId if not provided
        };

       try {
            let result;
            if (isEditMode) {
                result = await ProjectService.update(initialData.id, projectData);
            } else {
                result = await ProjectService.create(projectData);
            }
            
            onSuccess(result); 
            onClose();   
        } catch (err) {
            const message = err.response?.data || err.message || "Error saving project";
            setError(`Failed to save project: ${message}`);
        } finally {
            setIsSaving(false);
        }
    };

    return {
        formData,
        isSaving,
        error,
        handleChange,
        handleSubmit,
        isEditMode, // so that modal knows which title to render
        resetForm: () => setFormData(DEFAULT_EMPTY_FORM),
    };
};