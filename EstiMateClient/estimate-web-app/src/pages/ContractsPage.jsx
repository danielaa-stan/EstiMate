import React, { useEffect, useState } from "react";
import api from "../utils/axiosConfig";
import { formatCurrency } from "../utils/formatCurrency";
import "./ContractsPage.css";

const ContractsPage = () => {
  const [contracts, setContracts] = useState([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchContracts = async () => {
      try {
        const response = await api.get("/Contracts");
        setContracts(response.data);
      } catch (error) {
        console.error("Error fetching contracts:", error);
      } finally {
        setIsLoading(false);
      }
    };
    fetchContracts();
  }, []);

  if (isLoading) return <div className="loader">Loading contracts...</div>;

  return (
    <div className="contracts-page">
      <div className="contracts-header">
        <h1 className="page-title">My Contracts</h1>
        <p className="page-subtitle">
          Track your ongoing project agreements and milestones
        </p>
      </div>

      <div className="table-container">
        <table className="contracts-table">
          <thead>
            <tr>
              <th>Status</th>
              <th>Contractor</th>
              <th>Final Price</th>
              <th>Deadline</th>
              <th>Started Date</th>
            </tr>
          </thead>
          <tbody>
            {contracts.map((contract) => (
              <tr key={contract.id} className="table-row">
                <td>
                  <span
                    className={`status-badge ${contract.status.toLowerCase()}`}
                  >
                    {contract.status}
                  </span>
                </td>
                <td>
                  <div className="user-info">
                    <div className="user-avatar">
                      {contract.contractor?.fullName?.charAt(0)}
                    </div>
                    <span>{contract.contractor?.fullName}</span>
                  </div>
                </td>
                <td className="price-cell">
                  {formatCurrency(contract.finalPrice)}
                </td>
                <td>{new Date(contract.finalDeadline).toLocaleDateString()}</td>
                <td className="date-cell">
                  {new Date(contract.startedAt).toLocaleDateString()}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default ContractsPage;
