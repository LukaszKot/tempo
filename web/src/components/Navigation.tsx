import { NavLink } from 'react-router'

const sections = [
  { name: 'Timer', path: '/' },
  { name: 'Statistics', path: '/statistics' },
  { name: 'Settings', path: '/settings' },
]

export default function Navigation() {
  return (
    <nav className="navigation" aria-label="Sections">
      <ul>
        {sections.map((section) => (
          <li key={section.path}>
            <NavLink to={section.path} end>
              {section.name}
            </NavLink>
          </li>
        ))}
      </ul>
    </nav>
  )
}
