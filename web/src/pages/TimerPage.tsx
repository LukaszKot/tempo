import Typography from '@mui/material/Typography'
import TagSelector from '../tags/TagSelector'

export default function TimerPage() {
  return (
    <>
      <Typography variant="h1" sx={{ mb: 3 }}>
        Timer
      </Typography>
      <TagSelector />
    </>
  )
}
