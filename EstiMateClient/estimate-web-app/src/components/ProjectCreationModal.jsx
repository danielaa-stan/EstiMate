import React from "react";
import { createPortal } from "react-dom";
import { motion, AnimatePresence } from 'framer-motion';
import { useProjectForm } from "../hooks/useProjectForm.js";
import "./ProjectCreationModal.css";

const ProjectCreationModal = ({ onClose, onSuccess, initialData = null }) => {
  const isEditMode = !!initialData;

  // ALL FORM LOGIC comes from useProjectForm HOOK
  const { formData, isSaving, error, handleChange, handleSubmit } =
    useProjectForm({ onSuccess, onClose, initialData }); // passing callbacks

  const modalContent = (
    <AnimatePresence>
      <motion.div
        className="modal-overlay"
        initial={{ opacity: 0 }}
        animate={{ opacity: 1 }}
        exit={{ opacity: 0 }}
        onClick={onClose}
      >
        <motion.div
          className="modal-content"
          onClick={(e) => e.stopPropagation()}
          initial={{ y: 12, opacity: 0, scale: 0.995 }}
          animate={{ y: 0, opacity: 1, scale: 1 }}
          exit={{ y: 12, opacity: 0, scale: 0.995 }}
          transition={{ duration: 0.22 }}
        >
        {/* Header */}
        <div className="modal-header">
          <h2 className="modal-title">
            {isEditMode ? "Edit Project" : "Create New Project"}
          </h2>
          <button className="close-btn" onClick={onClose}>
            ✕
          </button>
        </div>

        {/* Body / Form */}
        <form onSubmit={handleSubmit} className="modal-form">
          {error && <div className="form-error">{error}</div>}

          {/* Title */}
          <label className="form-label" htmlFor="title">
            Title
          </label>
          <input
            id="title"
            name="title"
            type="text"
            value={formData.title}
            onChange={handleChange}
            className="form-input"
            placeholder="e.g., E-commerce Website Development"
            required
          />

          {/* Description */}
          <label className="form-label" htmlFor="description">
            Description
          </label>
          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleChange}
            className="form-textarea"
            placeholder="Detailed description of the required features and goals."
            rows="4"
            required
          />

          {/* Budget & Duration (Grid layout) */}
          <div className="form-grid-row">
            <div>
              <label className="form-label" htmlFor="initialBudget">
                Budget Estimate (UAH/USD)
              </label>
              <input
                id="initialBudget"
                name="initialBudget"
                type="number"
                min="0"
                step="0.01"
                value={formData.initialBudget}
                onChange={handleChange}
                className="form-input"
                placeholder="5000"
                required
              />
            </div>
            <div>
              <label className="form-label" htmlFor="estimatedDeadlineDays">
                {isEditMode ? "Additional Days (from now)" : "Duration (Days)"}
              </label>
              <input
                id="estimatedDeadlineDays"
                name="estimatedDeadlineDays"
                type="number"
                min="1"
                step="1"
                value={formData.estimatedDeadlineDays}
                onChange={handleChange}
                className="form-input"
                placeholder="60"
                required
              />
            </div>
          </div>

          {/* Footer / Actions */}
          <div className="modal-footer">
            <button
              type="button"
              className="btn btn-secondary"
              onClick={onClose}
              disabled={isSaving}
            >
              Cancel
            </button>
            <button
              type="submit"
              className="btn btn-primary"
              disabled={isSaving}
            >
              {isSaving
                ? "Saving..."
                : isEditMode
                ? "Save Changes"
                : "Create Project"}
            </button>
          </div>
        </form>
        </motion.div>
      </motion.div>
    </AnimatePresence>
  );

  return createPortal(modalContent, document.body);
};

export default ProjectCreationModal;
