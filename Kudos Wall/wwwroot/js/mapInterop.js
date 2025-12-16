window.kudosMap = {
    markUp: (elementId, lat, lng, zoom) => {
        const element = document.getElementById(elementId);
        if (!element) return;

        const center = { lat, lng };

        const map = new google.maps.Map(element, {
            center,
            zoom,
            mapTypeControl: true,
            streetViewControl: true,
        });

        const marker = new google.maps.Marker({
            position: center,
            map,
            title: "Blacklight Software"
        });

       
        const infoWindow = new google.maps.InfoWindow({
            content: `
            <div style="font-family: Arial; padding: 4px 6px;">
            <img src="https://pbs.twimg.com/profile_images/1265212439773282305/hffDO4_D_400x400.jpg" style="width: 20px; height: 20px;" alt="Blacklight Software Logo"/>
          <b>Blacklight Software</b><br/>
          <span style="font-size: 12px; color: #666;">S Park Way, Wakefield</span>
          <span style="font-size: 12px; color: #666;">WF2 0XJ</span>
        </div>`
        });


        marker.addListener("click", () => {
            infoWindow.open({ map, anchor: marker });
        });
    }
};
