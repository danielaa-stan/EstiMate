import React from 'react';
import './ProjectCard.css'; 

const AddProjectCard = ({ onClick }) => {
    return (
        <div 
            className="project-card add-new" 
            onClick={onClick}
            role="button"
            tabIndex="0"
            aria-label="Add new project"
        >
            <div className="add-new-content">
                <span className="add-new-icon">+</span>
                <span className="add-new-text">Add project</span>
            </div>
        </div>
    );
};

export default AddProjectCard;