import React from 'react';
import { NavLink, Outlet } from 'react-router-dom';
import './Layout.css';

const Layout = () => {
  return (
    <div className="app-shell">
      <header className="brand-header">
        <div className="header-inner">
          <div className="brand-logo">
            <span className="logo-accent">Esti</span>MATE
          </div>
          <nav className="main-nav">
            <NavLink to="/projects" className={({ isActive }) => isActive ? "nav-link active" : "nav-link"}>
              Projects
            </NavLink>
            <NavLink to="/contracts" className={({ isActive }) => isActive ? "nav-link active" : "nav-link"}>
              Contracts
            </NavLink>
            <NavLink to="/settings" className={({ isActive }) => isActive ? "nav-link active" : "nav-link"}>
              Settings
            </NavLink>
          </nav>
          <div className="user-section">
            <div className="user-badge">User</div>
          </div>
        </div>
      </header>

      {/* Page content will be rendered here */}
      <main>
        <div className="page-container">
          <Outlet />
        </div>
      </main>
    </div>
  );
};

export default Layout;