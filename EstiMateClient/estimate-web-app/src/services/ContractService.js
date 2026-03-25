import api from "../utils/axiosConfig.js";

const CONTRACT_API_URL = "/Contracts"; // API endpoint for contracts

export const ContractService = {
  async getContractByBidId(bidId) {
    if (!bidId) throw new Error("Bid ID is required to fetch contract.");
    try {
      const response = await api.get(`${CONTRACT_API_URL}/bid/${bidId}`);
      return response.data;
    } catch (error) {
      if (error.response && error.response.status === 404) {
        return null;
      }
      console.error(`Error fetching contract for Bid ID ${bidId}:`, error);
      throw error;
    }
  },

  async getAll() {
    const response = await api.get("/Contracts");
    return response.data;
  },

  async createContract(contractDto) {
    if (!contractDto) throw new Error("Contract DTO is required.");
    try {
      // call POST /api/Contracts
      const response = await api.post(CONTRACT_API_URL, contractDto);
      return response.data;
    } catch (error) {
      console.error("Error creating contract:", error);
      throw error;
    }
  },

  // Mark project as complete 
  async completeProject(projectId) {
    try {
      await api.put(`/Contracts/project/${projectId}/complete`);
    } catch (error) {
      console.error("Failed to complete project:", error);
      throw error;
    }
  },
};
