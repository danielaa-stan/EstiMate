
import api from '../utils/axiosConfig.js'; 
import { ProjectService } from './ProjectService.js';

const BIDS_API_URL = '/Bids'; 
const CONTRACTS_API_URL = '/Contracts';
import { ContractService } from './ContractService.js';

export const BidsService = {
    async getBidsByProjectId(projectId) {
        if (!projectId) throw new Error("Project ID is missing.");
        try {
            // GET /api/Bids/project/{projectId}
            const response = await api.get(`${BIDS_API_URL}/project/${projectId}`);
            
            return response.data;
        } catch (error) {
            console.error(`Error while fetching bids for Project ID ${projectId}:`, error);
            throw error; 
        }
    },

    async getBidById(bidId) {
        if (!bidId) throw new Error("Bid ID is missing.");
        try {
            // GET /api/Bids/{bidId}
            const response = await api.get(`${BIDS_API_URL}/${bidId}`);
            return response.data;
        } catch (error) {
            console.error(`Error fetching bid ID ${bidId}:`, error);
            throw error; 
        }
    },

    async accept(projectId, bidId, bidDetails) {
        if (!projectId || !bidId || !bidDetails) throw new Error("Missing required data for contract creation.");

        try { 
            const contractCreationDto = {
                AcceptedBidId: bidId, 
                FinalPrice: bidDetails.price, 
                FinalDeadline: new Date(Date.now() + bidDetails.deliveryDays * 24 * 60 * 60 * 1000).toISOString(),
            };
            
            const newContract = await ContractService.createContract(contractCreationDto);
            return newContract; 

        } catch (error) {
            console.error(`Failed to accept bid ${bidId} for project ${projectId}:`, error);
            throw error;
        }
    },

   // reject bid (locally)
    async reject(bidId) {
        if (!bidId) throw new Error("Bid ID is required.");
        console.log(`Bid ${bidId} has been rejected.`);
    },
};