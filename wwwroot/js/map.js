window.initMap = (reports) => {
    // Default to Cape Town coordinates
    var ctCoords = [-33.9249, 18.4241];
    
    var map = L.map('map').setView(ctCoords, 13);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    reports.forEach(r => {
        var marker = L.marker([r.latitude, r.longitude]).addTo(map);
        marker.bindPopup(`<b>${r.title}</b><br>${r.description}`);
    });
    
    setTimeout(function(){ map.invalidateSize()}, 300);
}
