import React, { useState, useEffect } from "react";
import { BidsService } from "../services/BidService.js";
import { formatCurrency } from "../utils/formatCurrency.js";
import "./BidsList.css";

const BidItem = ({ bid, onSelectBid }) => {
    const isAccepted = bid.isAccepted;
    const itemClassName = `bid-item ${isAccepted ? 'is-accepted' : ''}`;
    //green icon for accepted bids
    const AcceptedIndicator = isAccepted ? (
        <span className="bid-status-icon" title="Bid Accepted">
            ✅
        </span>
    ) : null;

   const rawPrice = bid.price;
    
    // convert price to number if it's a string
    const priceValue = (typeof rawPrice === 'string' ? parseFloat(rawPrice) : rawPrice);
    
    const priceToDisplay = (priceValue === null || priceValue === undefined || isNaN(priceValue))
        ? 'N/A' 
        : formatCurrency(priceValue);
        
    // Format submission date
   let dateToDisplay = 'N/A';
    if (bid.submittedAt) { 
        try {
            dateToDisplay = new Date(bid.submittedAt).toLocaleDateString('en-US'); 
        } catch (e) {
            dateToDisplay = 'Invalid Date';
        }
    }

    const contractorName = bid.contractor?.fullName || "Anonymous Contractor";

    return (
        <div className={itemClassName} onClick={() => onSelectBid(bid.id)}>
            <div className="bid-meta">
                <span className="bid-contractor">
                    {contractorName}
                </span>
                <span className="bid-date">
                    Date Submitted: {dateToDisplay}
                </span>
            </div>

           <div className="bid-status"> 
                <span className="bid-price">
                    {priceToDisplay}
                </span>
                {AcceptedIndicator}
            </div>
        </div>
    );
};

const BidsList = ({ projectId, onSelectBid }) => {
  const [bids, setBids] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchBids = async () => {
      setIsLoading(true);
      try {
        const data = await BidsService.getBidsByProjectId(projectId);
        setBids(data);
        setError(null);
      } catch {
        setError("Failed to load bids.");
      } finally {
        setIsLoading(false);
      }
    };

    fetchBids();
  }, [projectId]);

  if (isLoading) {
    return <div className="bids-state">Loading bids…</div>;
  }

  if (error) {
    return <div className="bids-state error">{error}</div>;
  }

  return (
    <div className="bids-list">
      <div className="bids-header">
        Active bids <span className="bids-count">{bids.length}</span>
      </div>

      {bids.length === 0 ? (
        <div className="bids-empty">
          No bids available at the moment.
        </div>
      ) : (
        <div className="bids-items">
          {bids.map((bid) => (
            <BidItem key={bid.id} bid={bid} onSelectBid={onSelectBid} />
          ))}
        </div>
      )}
    </div>
  );
};

export default React.memo(BidsList);
