import React, { useEffect, useState } from "react";
import "../styles/LazyGallery.css";

function BandGallery({ mediaItems }) {
  const [mounted, setMounted] = useState(false);

  useEffect(() => {
    setMounted(true);
  }, []);

  const handleSize = (media) => {
    const width = media.videoWidth || media.naturalWidth;
    const height = media.videoHeight || media.naturalHeight;
    const parent = media.closest(".puzzle-item");
    if (!parent) return;

    const diff = Math.abs(width - height);

    if (width > height && diff > 100) {
      parent.classList.add("horizontal");
    } else if (height > width && diff > 100) {
      parent.classList.add("vertical");
    } else {
      parent.classList.add("square");
    }
  };

  return (
    <div className="puzzle-gallery-grid">
      {mounted &&
        mediaItems.map((item, index) => (
          <div className="puzzle-item" key={index}>
            {item.type === "image" ? (
              <img
                src={item.src}
                alt={`media-${index}`}
                className="media-puzzle"
                onLoad={(e) => handleSize(e.target)}
              />
            ) : (
              <video
                src={item.src}
                controls
                className="media-puzzle"
                onLoadedMetadata={(e) => handleSize(e.target)}
              />
            )}
          </div>
        ))}
    </div>
  );
}

export default BandGallery;
