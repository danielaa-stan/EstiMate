import React from 'react';
import { createPortal } from 'react-dom';
import { motion, AnimatePresence } from 'framer-motion';
import './ProjectCreationModal.css';

const ConfirmationModal = ({
  title = "Confirm Action",
  message = "Are you sure?",
  onConfirm,
  onCancel,
  confirmText = "Confirm",
  cancelText = "Cancel",
  isDanger = false,
  isLoading = false
}) => {
  const handleConfirmClick = async (e) => {
    e && e.preventDefault();
    e && e.stopPropagation();
    console.log("=== CONFIRM BUTTON CLICKED ===");
    try {
      await onConfirm();
      console.log("=== CONFIRM COMPLETED ===");
    } catch (error) {
      console.error("=== CONFIRM ERROR ===", error);
    }
  };

  const modal = (
    <motion.div
      className="modal-overlay"
      initial={{ opacity: 0 }}
      animate={{ opacity: 1 }}
      exit={{ opacity: 0 }}
      onClick={onCancel}
    >
      <motion.div
        className="modal-content confirmation-modal"
        onClick={e => e.stopPropagation()}
        initial={{ y: 12, opacity: 0, scale: 0.995 }}
        animate={{ y: 0, opacity: 1, scale: 1 }}
        exit={{ y: 12, opacity: 0, scale: 0.995 }}
        transition={{ duration: 0.22 }}
      >
        <div className="modal-header">
          <h2 className="modal-title">{title}</h2>
          <button className="close-btn" onClick={onCancel}>✕</button>
        </div>
        <div className="modal-body">
          <p className="confirmation-message">{message}</p>
        </div>
        <div className="modal-footer">
          <button 
            className="btn btn-secondary" 
            onClick={onCancel}
            disabled={isLoading}
          >
            {cancelText}
          </button>
          <button 
            type="button"
            className={`btn ${isDanger ? 'btn-danger' : 'btn-primary'}`} 
            onClick={handleConfirmClick}
            disabled={isLoading}
          >
            {confirmText}
          </button>
        </div>
      </motion.div>
    </motion.div>
  );

  return createPortal(
    <AnimatePresence>{modal}</AnimatePresence>,
    document.body
  );
};

export default ConfirmationModal;
