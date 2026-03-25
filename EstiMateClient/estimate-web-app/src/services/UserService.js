import axios from 'axios';

// URL of the User API endpoint
const API_URL = 'https://localhost:7293/api/Users';

export const UserService = {
  // Method to get all users
  getAllUsers: async () => {
    try {
      const response = await axios.get(API_URL);
      return response.data;
    } catch (error) {
      console.error("Error getting users: ", error);
      throw error;
    }
  },
  // other user-related methods can be added here
};