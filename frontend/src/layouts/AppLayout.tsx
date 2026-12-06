import { useState } from 'react'
import { Outlet } from 'react-router'
import Footer from '@/components/temporary/Footer'
import Navbar from '@/components/temporary/Navbar'
import Sidebar from '@/components/temporary/Sidebar'

/** Layout for authenticated pages: navbar, sidebar and the routed page content. */
function AppLayout() {
  const [sidebarOpen, setSidebarOpen] = useState(false)

  return (
    <div className="flex min-h-screen flex-col">
      <a
        href="#main-content"
        className="sr-only focus:not-sr-only focus:absolute focus:z-10 focus:bg-white focus:p-2"
      >
        Skip to content
      </a>
      <Navbar sidebarOpen={sidebarOpen} onToggleSidebar={() => setSidebarOpen((open) => !open)} />
      <div className="flex flex-1 flex-col md:flex-row">
        <Sidebar open={sidebarOpen} onNavigate={() => setSidebarOpen(false)} />
        <div id="main-content" className="min-w-0 flex-1">
          <Outlet />
        </div>
      </div>
      <Footer />
    </div>
  )
}

export default AppLayout
