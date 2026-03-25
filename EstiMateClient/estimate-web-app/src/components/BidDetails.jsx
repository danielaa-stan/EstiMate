import React, { useState, useEffect, useCallback } from "react";
import { BidsService } from "../services/BidService.js";
import { formatCurrency } from "../utils/formatCurrency.js";
import "./BidDetails.css";
import ContractDetails from "./ContractDetails.jsx";
import { ContractService } from "../services/ContractService.js";
import { useProjects } from "../context/ProjectContext";
const LOCAL_REJECTED_BIDS = new Set();

//use property row component for better structure
const PropertyRow = ({ label, children }) => (
  <div className="property-row">
    <span className="property-label">{label}</span>
    <span className="property-value">{children}</span>
  </div>
);

const BidDetails = ({ bidId, projectId, onBack }) => {
  const { projects, refreshProjects } = useProjects();

  const [bid, setBid] = useState(null);
  const [contract, setContract] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  const [isLocallyRejected, setIsLocallyRejected] = useState(
    LOCAL_REJECTED_BIDS.has(bidId)
  );

  const currentProject = projects.find((p) => p.id === projectId);
  const isProjectClosed = currentProject && currentProject.status !== "Open";

  const fetchDetails = useCallback(async () => {
    setIsLoading(true);
    try {
      // bid fetch
      const bidData = await BidsService.getBidById(bidId);
      setBid(bidData);

      // if bid is accepted, fetch contract
      if (bidData && bidData.isAccepted) {
        const contractData = await ContractService.getContractByBidId(bidId);
        setContract(contractData);
      } else {
        setContract(null);
      }

      setError(null);
    } catch (err) {
      setError("Failed to load details.");
      console.error("Details fetch failed:", err);
    } finally {
      setIsLoading(false);
    }
  }, [bidId]);

  useEffect(() => {
    if (bidId) {
      fetchDetails();
    }
  }, [bidId, fetchDetails]);

  const handleAccept = async () => {
    setIsLoading(true);
    try {
      await BidsService.accept(projectId, bidId, bid);
      await fetchDetails();
      refreshProjects();
    } catch (error) {
      console.error("Failed to accept bid:", error);
      alert("Failed to accept bid: " + error.message);
    } finally {
      setIsLoading(false);
    }
  };

  const handleReject = async () => {
    setIsLoading(true);
    try {
      // await reject API call
      await BidsService.reject(bidId);
      setIsLocallyRejected(true);
      LOCAL_REJECTED_BIDS.add(bidId); // mark as locally rejected
      onBack();
    } catch (error) {
      console.error("Failed to reject bid:", error);
      alert("Failed to reject bid: " + (error.message || "Unknown error"));
    } finally {
      setIsLoading(false);
    }
  };

  if (isLoading)
    return <div className="panel-center">Loading bid details...</div>;
  if (error) return <div className="panel-center error">{error}</div>;
  if (!bid) return <div className="panel-center">Bid not found.</div>;

  const isBidAccepted = bid.isAccepted;
  const isFinalized = isBidAccepted || isLocallyRejected || isProjectClosed;

  const buttonsDisabled = isLoading || isFinalized;

  if (contract) {
    return (
      <div className="bid-details-view">
        <button onClick={onBack} className="bid-back">
          ← Back to Bids
        </button>
        <ContractDetails contract={contract} />
      </div>
    );
  }

  const contractorName = bid.contractor?.fullName || "N/A";

  return (
    <div className="bid-details-view">
      {/* Back button */}
      <button onClick={onBack} className="bid-back">
        ← Bids
      </button>

      {/* Title */}
      <h2 className="panel-title bid-title"> Offer from {contractorName}</h2>

      {/* Properties */}
      <div className="panel-properties">
        <PropertyRow label="Contractor">{contractorName}</PropertyRow>

        <PropertyRow label="Offered price">
          <span className="bid-price">{formatCurrency(bid.price)}</span>
        </PropertyRow>

        <PropertyRow label="Delivery">
          {bid.deliveryDays || "N/A"} days
        </PropertyRow>

        <PropertyRow label="Submitted">
          {bid.submittedAt
            ? new Date(bid.submittedAt).toLocaleDateString("en-US")
            : "N/A"}
        </PropertyRow>

        <PropertyRow label="Status">
          <span
            className={`status-pill ${
              bid.isAccepted ? "status-accepted" : "status-pending"
            }`}
          >
            {bid.isAccepted ? "Accepted" : "Pending"}
          </span>
        </PropertyRow>
      </div>
      {!isFinalized && (
        <div className="bid-actions-footer">
                   {" "}
          <button
            className="btn btn-secondary"
            onClick={handleReject}
            disabled={buttonsDisabled}
          >
                        {buttonsDisabled ? "Processing..." : "Reject Bid"}     
               {" "}
          </button>
                   {" "}
          <button
            className="btn btn-primary"
            onClick={handleAccept}
            disabled={buttonsDisabled}
          >
                        {buttonsDisabled ? "Processing..." : "Accept & Award"} 
                   {" "}
          </button>
                 {" "}
        </div>
      )}

      {/* Message */}
      {bid.message && (
        <section className="panel-section">
          <h3>Contractor message</h3>
          <p>{bid.message}</p>
        </section>
      )}
    </div>
  );
};

export default React.memo(BidDetails);
