import React from "react";
import { formatCurrency } from "../utils/formatCurrency";
import "./ProjectCard.css";

const ProjectCard = ({ project, onClick }) => {

  if (!project) return <div>No project data</div>;

  return (
    <div className="project-card" onClick={onClick}>
      <div className="card-header">
        <h3>{project.title || "Untitled project"}</h3>
      </div>

      <div className="card-body">
        <p className="budget">
          {formatCurrency(project.initialBudget)}
        </p>

        <p className="manager">
          <span>Manager:</span> {project.buyer?.fullName || "Not assigned"}
        </p>
      </div>
    </div>
  );
};

export default ProjectCard;
