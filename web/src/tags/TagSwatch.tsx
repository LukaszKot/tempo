import Box from '@mui/material/Box'

export default function TagSwatch({ color }: { color: string }) {
  return (
    <Box
      component="span"
      sx={{
        width: 14,
        height: 14,
        flexShrink: 0,
        borderRadius: '50%',
        bgcolor: color,
      }}
    />
  )
}
