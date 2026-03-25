// import React from "react";
// import { Routes, Route } from "react-router-dom";
// import ProjectsPage from "./pages/ProjectsPage.jsx";
// import "./App.css";
// import { ProjectProvider } from "./context/ProjectContext";

// function App() {
//   return (
//     <ProjectProvider>
//       <Routes>
//         <Route path="/" element={<ProjectsPage />} />
//         <Route path="*" element={<h1>404: Page Not Found</h1>} />
//       </Routes>
//     </ProjectProvider>
//   );
// }
// export default App;

import React from "react";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { ProjectProvider } from "./context/ProjectContext";
import Layout from "./components/Layout";
import ProjectsPage from "./pages/ProjectsPage";
import ContractsPage from "./pages/ContractsPage"; // Ваша нова сторінка
import "./App.css";

function App() {
  return (
    <ProjectProvider>
        <Routes>
          <Route path="/" element={<Layout />}>
            <Route index element={<Navigate to="/projects" replace />} /> 
            <Route path="projects" element={<ProjectsPage />} />
            <Route path="contracts" element={<ContractsPage />} />
            <Route path="*" element={<h1>404: Page Not Found</h1>} />
          </Route>
        </Routes>
    </ProjectProvider>
  );
}

export default App;