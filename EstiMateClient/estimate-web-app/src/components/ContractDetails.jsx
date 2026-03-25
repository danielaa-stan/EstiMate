import React from 'react';
import { formatCurrency } from '../utils/formatCurrency.js';

// component for displaying a label-value pair
const PropertyRow = ({ label, children }) => (
  <div className="property-row">
    <span className="property-label">{label}</span>
    <span className="property-value">{children}</span>
  </div>
);

// Component to display contract details
const ContractDetails = ({ contract }) => {
    
    const contractorName = contract.contractor?.fullName || 'N/A';

    // Determine status class for styling
    const statusClass = contract.status ? contract.status.toLowerCase().replace(/\s/g, '-') : 'draft';

    return (
        <div className="contract-details-view">
            <h2 className="panel-title bid-title">Contract Details</h2>
            
            <div className="panel-properties">
                <PropertyRow label="Contractor">
                    {contractorName}
                </PropertyRow>
                
                <PropertyRow label="Final Price">
                    <span className="font-bold text-green-600">{formatCurrency(contract.finalPrice)}</span>
                </PropertyRow>
                
                <PropertyRow label="Final Deadline">
                    {contract.finalDeadline ? new Date(contract.finalDeadline).toLocaleDateString('en-US') : 'N/A'}
                </PropertyRow>
                
                <PropertyRow label="Start Date">
                    {contract.startedAt ? new Date(contract.startedAt).toLocaleDateString('en-US') : 'N/A'}
                </PropertyRow>
                
                <PropertyRow label="Status">
                    <span className={`status-pill status-${statusClass}`}>
                        {contract.status || 'Draft'}
                    </span>
                </PropertyRow>
            </div>
            
            <section className="panel-section">
                <h3>Additional Info</h3>
                <p>This bid was successfully accepted and converted into a final contract.</p>
            </section>
        </div>
    );
};

export default ContractDetails;