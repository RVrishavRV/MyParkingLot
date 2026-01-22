import React from 'react'

function ContentHeader({ header, subtitle }) {
  return (
    <div style={{
      display: "flex",
      flexDirection: "column", 
      marginBottom: "20px",
      gap: "1px"
    }}>
      <h2 style={{
        margin: "0",
        fontSize: "2rem",
        fontWeight: "600",
        color: "#1d1d1f",
        lineHeight: "1.2"
      }}>
        {header}
      </h2>
      <p style={{
        margin: "0",
        fontSize: "1rem",
        color: "#6e6e73",
        lineHeight: "1.5",
        maxWidth: "600px"
      }}>
        {subtitle}
      </p>
    </div>
  )
}

export default ContentHeader
