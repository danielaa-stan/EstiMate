import React, { useEffect, useState } from "react";
import { ProjectService } from "../services/ProjectService";
import ProjectCard from "../components/ProjectCard";
import "./ProjectsPage.css";
import ProjectSidePanel from "../components/ProjectSidePanel.jsx";
import AddProjectCard from "../components/AddProjectCard.jsx";
import ProjectCreationModal from "../components/ProjectCreationModal.jsx";
import { useProjects } from "../context/ProjectContext.jsx";

const ProjectsPage = () => {
  const { projects, isLoading, error, refreshProjects } = useProjects();
  const [openProjectId, setOpenProjectId] = useState(null);
  const [isCreationModalOpen, setIsCreationModalOpen] = useState(false);

  const handleOpenCreationModal = () => {
    setIsCreationModalOpen(true);
  };

  const handleProjectCreated = () => {
    //close modal and refresh projects list
    setIsCreationModalOpen(false);
    refreshProjects();
  };

  const handleProjectClick = (id) => {
    setOpenProjectId(id);
  };

  const handleClosePanel = () => {
    setOpenProjectId(null);
  };

  if (isLoading) return <div className="page-message">Loading projects...</div>;
  if (error) return <div className="page-message error">{error}</div>;

  return (
    <div className="projects-container">
      <div className="page-intro">
        <div>
          <h1 className="page-title">My Projects</h1>
          <p className="page-subtitle">
            You have {projects.length} active construction estimates
          </p>
        </div>
        <button
          className="create-btn-top"
          onClick={() => setIsCreationModalOpen(true)}
        >
          + New Project
        </button>
      </div>

      <div className="project-list-grid">
        {projects.map((project) => (
          <ProjectCard
            key={project.id}
            project={project}
            onClick={() => setOpenProjectId(project.id)}
          />
        ))}
        <AddProjectCard onClick={() => setIsCreationModalOpen(true)} />
      </div>

      {/* Side Panel */}
      {openProjectId && (
        <ProjectSidePanel
          projectId={openProjectId}
          onClose={() => setOpenProjectId(null)}
        />
      )}

      {/* Creation Modal */}
      {isCreationModalOpen && (
        <ProjectCreationModal
          onClose={() => setIsCreationModalOpen(false)}
          onSuccess={() => {
            setIsCreationModalOpen(false);
            refreshProjects();
          }}
        />
      )}
    </div>
  );
};

export default ProjectsPage;
