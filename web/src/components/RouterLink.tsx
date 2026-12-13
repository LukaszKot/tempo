import { forwardRef } from 'react'
import { NavLink, type NavLinkProps } from 'react-router'

const RouterLink = forwardRef<
  HTMLAnchorElement,
  Omit<NavLinkProps, 'to'> & { href: NavLinkProps['to'] }
>(({ href, ...props }, ref) => <NavLink ref={ref} to={href} end {...props} />)

export default RouterLink
