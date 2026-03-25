import React, { useState, useRef } from "react";
import useOutsideClick from "../hooks/useOutsideClick.js";
import "./ProjectActionsMenu.css";
import ConfirmationModal from "./ConfirmationModal.jsx";

const ProjectActionsMenu = ({ onEdit, onDelete, projectStatus }) => {
  const [isOpen, setIsOpen] = useState(false);
  const [isConfirmOpen, setIsConfirmOpen] = useState(false);
  const ref = useRef();

  useOutsideClick(ref, () => {
    if (!isConfirmOpen) {
      setIsOpen(false);
    }
  });

  const toggleMenu = () => setIsOpen(!isOpen);

  const isEditable = projectStatus === "Open" || projectStatus === "Draft";

  const handleConfirmDelete = () => {
    console.log("Confirm delete → closing modal first");
    setIsConfirmOpen(false);
    onDelete?.();
  };

  const handleDeleteClick = () => {
    console.log("Delete clicked, opening confirmation modal");
    setIsOpen(false); // close menu first
    setIsConfirmOpen(true); // open confirmation modal
  };

  const handleEditClick = () => {
    if (!isEditable) return; // prevent editing if not allowed
    onEdit();
    setIsOpen(false);
  };
  //   console.log("ProjectActionsMenu props:", { onDelete });

  return (
    <div className="project-actions-container" ref={ref}>
      <button
        className="actions-toggle-btn"
        onClick={toggleMenu}
        aria-label="Project actions"
      >
        <span className="dots">•••</span>
      </button>

      {isOpen && (
        <div className="actions-dropdown">
          <button
            className={`dropdown-item edit ${!isEditable ? "disabled" : ""}`}
            onClick={handleEditClick}
            disabled={!isEditable}
            title={!isEditable ? "Cannot edit active projects" : ""}
          >
            Edit Project
          </button>
          <button className="dropdown-item delete" onClick={handleDeleteClick}>
            Delete Project
          </button>
        </div>
      )}
      {isConfirmOpen && (
        <ConfirmationModal
          title="Delete Project"
          message="Are you sure you want to permanently delete this project?"
          onCancel={() => setIsConfirmOpen(false)}
          onConfirm={async (e) => {
            if (e && e.stopPropagation) e.stopPropagation();
            console.log("=== ProjectActionsMenu: onConfirm Triggered ===");
            await handleConfirmDelete();
          }}
          confirmText="Delete"
          isDanger={true}
        />
      )}
    </div>
  );
};

export default ProjectActionsMenu;
