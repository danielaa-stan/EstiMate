import React, { useState, useEffect, useRef } from "react";
import { createPortal } from "react-dom";
import { motion, AnimatePresence } from 'framer-motion';
import { ProjectService } from "../services/ProjectService.js";
import { formatCurrency } from "../utils/formatCurrency.js";
import BidsList from "./BidsList.jsx";
import BidDetails from "./BidDetails.jsx";
import useOutsideClick from "../hooks/useOutsideClick.js";
import "./ProjectSidePanel.css";
import ProjectActionsMenu from "./ProjectActionsMenu.jsx";
import { useProjects } from "../context/ProjectContext.jsx";
import ProjectCreationModal from "./ProjectCreationModal.jsx";
import { ContractService } from "../services/ContractService.js";

const ProjectSidePanel = ({ projectId, onClose }) => {
  const ref = useRef();

  const { refreshProjects } = useProjects();

  const [project, setProject] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);
  const [selectedBidId, setSelectedBidId] = useState(null);
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);

  const [isCompleting, setIsCompleting] = useState(false);

  const handleCompleteProject = async () => {
    setIsCompleting(true);
    try {
      await ContractService.completeProject(project.id);
      const updatedData = await ProjectService.getById(projectId);
      setProject(updatedData);
      refreshProjects();
    } catch (err) {
      console.error(err);
      alert("Failed to complete project. Make sure the API route is correct.");
    } finally {
      setIsCompleting(false);
    }
  };

  const [isVisible, setIsVisible] = useState(true);
  const [showHeavyContent, setShowHeavyContent] = useState(false);

  const animateClose = (delay = 240) => {
    setIsVisible(false);
    setTimeout(() => onClose && onClose(), delay);
  };

  const handleDeleteProject = async () => {
    console.log("Confirmation received, deleting project...");

    // Close the panel immediately to keep animation smooth,
    // then perform deletion + refresh in background to avoid blocking UI.
    animateClose();

    ProjectService.remove(projectId)
      .then(() => {
        try {
          refreshProjects();
        } catch (e) {
          console.error('Refresh failed after delete', e);
        }
      })
      .catch((err) => {
        console.error("Delete failed:", err);
        // Note: panel already closed; surface errors via global handler or toast
      });
  };

  const handleEditProject = () => {
    console.log(`Starting edit mode for project ID: ${projectId}`);
    if (project.status === "Open" || project.status === "Draft") {
      setIsEditModalOpen(true);
    } else {
      alert("This project is already in progress and cannot be edited.");
    }
  };

  const handleEditSuccess = (updatedProject) => {
    setProject(updatedProject);
    setIsEditModalOpen(false);
    refreshProjects();
  };

  useEffect(() => {
    setSelectedBidId(null);
  }, [projectId]);

  // show heavy children after a short delay so animations start first
  useEffect(() => {
    if (!isVisible) {
      setShowHeavyContent(false);
      return;
    }
    const t = setTimeout(() => setShowHeavyContent(true), 20);
    return () => clearTimeout(t);
  }, [isVisible]);

  useEffect(() => {
    if (!projectId) return;
    const fetchProject = async () => {
      setIsLoading(true);
      try {
        const data = await ProjectService.getById(projectId);
        setProject(data);
      } catch {
        setError("Failed to load project details.");
      } finally {
        setIsLoading(false);
      }
    };

    // Defer heavy fetch slightly to allow opening animation to start
    const timer = setTimeout(() => {
      fetchProject();
    }, 60);

    return () => clearTimeout(timer);
  }, [projectId]);

  const renderContent = () => {
    if (isLoading) {
      return (
        <div className="panel-center">
          <div className="spinner" />
          <p>Loading…</p>
        </div>
      );
    }

    if (error) {
      return <div className="panel-center error">{error}</div>;
    }

    if (!project) {
      return <div className="panel-center">Project not found.</div>;
    }

    if (selectedBidId) {
      return (
        <div className="panel-layout">
          <div className="panel-body">
            <div className="bid-details-wrapper">
              <BidDetails
                bidId={selectedBidId}
                projectId={projectId}
                onBack={() => setSelectedBidId(null)}
              />
            </div>
          </div>
        </div>
      );
    }

    const isBidView = !!selectedBidId;

    return (
      <div className="panel-layout">
        {/* Header */}
        <div className="panel-header">
          {/* Actions menu */}
          {!isBidView && (
            <div className="panel-actions-wrapper">
              <ProjectActionsMenu
                onEdit={handleEditProject}
                onDelete={handleDeleteProject}
                projectStatus={project.status}
              />
            </div>
          )}
          <div className="panel-actions-wrapper">
            <button onClick={onClose} className="close-btn" aria-label="Close">
              ✕
            </button>
          </div>
        </div>

        {/* Scrollable body */}
        <div className="panel-body">
          <h1 className="panel-title">{project.title}</h1>

          {/* Properties */}
          <div className="panel-properties">
            <PropertyRow label="Budget">
              {formatCurrency(project.initialBudget)}
            </PropertyRow>
            <PropertyRow label="Buyer/Manager">
              {project.buyer?.fullName ||
                project.projectManager ||
                "Not assigned"}
            </PropertyRow>
            <PropertyRow label="Status">
              <div
                style={{ display: "flex", alignItems: "center", gap: "12px" }}
              >
                <span className="status-pill">{project.status}</span>

                {project.status === "In Progress" && (
                  <button
                    className={`btn-status-complete ${
                      isCompleting ? "loading" : ""
                    }`}
                    onClick={handleCompleteProject}
                    disabled={isCompleting}
                  >
                    {isCompleting ? "Processing..." : "Mark as Completed"}
                  </button>
                )}
              </div>
            </PropertyRow>
            {project.postDate && (
              <PropertyRow label="Posted Date">
                {new Date(project.postDate).toLocaleDateString("en-US")}
              </PropertyRow>
            )}
            {project.estimatedDeadline && (
              <PropertyRow label="Deadline">
                {new Date(project.estimatedDeadline).toLocaleDateString(
                  "en-US"
                )}
              </PropertyRow>
            )}
          </div>

          {project.description && (
            <section className="panel-section">
              <h3>Description</h3>
              <p>{project.description}</p>
            </section>
          )}

          <section className="panel-section">
            <h3>Bids</h3>
            {showHeavyContent ? (
              <BidsList projectId={projectId} onSelectBid={setSelectedBidId} />
            ) : (
              <div className="bids-state">Loading bids…</div>
            )}
          </section>
        </div>
      </div>
    );
  };

  return createPortal(
    <AnimatePresence>
      {isVisible && (
        <>
          <motion.div
            className="panel-overlay"
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            onClick={() => animateClose()}
          />

          <motion.aside
            ref={ref}
            className="project-side-panel"
            initial={{ x: '100%', opacity: 0 }}
            animate={{ x: 0, opacity: 1 }}
            exit={{ x: '100%', opacity: 0 }}
            transition={{ type: 'tween', duration: 0.24 }}
          >
            {renderContent()}
          </motion.aside>

          {isEditModalOpen && (
            <ProjectCreationModal
              initialData={project} // pass current project data for editing
              onClose={() => setIsEditModalOpen(false)}
              onSuccess={handleEditSuccess}
            />
          )}
        </>
      )}
    </AnimatePresence>,
    document.body
  );
};

const PropertyRow = ({ label, children }) => (
  <div className="property-row">
    <span className="property-label">{label}</span>
    <span className="property-value">{children}</span>
  </div>
);

export default ProjectSidePanel;
