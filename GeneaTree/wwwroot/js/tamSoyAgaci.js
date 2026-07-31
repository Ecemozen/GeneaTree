 document.addEventListener("DOMContentLoaded", async () => {

     const container = document.getElementById("familyTreeContainer");
     const viewport = document.createElement("div");

     viewport.style.position = "absolute";
     viewport.style.left = "0";
     viewport.style.top = "0";
     viewport.style.transformOrigin = "0 0";

     container.appendChild(viewport);

    container.innerHTML = "";

    const svg =
        document.createElementNS("http://www.w3.org/2000/svg", "svg");

    svg.style.position = "absolute";
    svg.style.left = "0";
    svg.style.top = "0";
    svg.style.width = "5000px";
    svg.style.height = "5000px";

    container.appendChild(svg);

    const cardsLayer = document.createElement("div");

    cardsLayer.style.position = "absolute";
    cardsLayer.style.left = "0";
    cardsLayer.style.top = "0";
    cardsLayer.style.width = "5000px";
    cardsLayer.style.height = "5000px";

    container.appendChild(cardsLayer);

    const elk = new ELK();

    const graph = {
        id: "root",

        layoutOptions: {
            "elk.algorithm": "layered",
            "elk.direction": "DOWN",

            "elk.spacing.nodeNode": "80",
            "elk.layered.spacing.nodeNodeBetweenLayers": "120",
            "elk.edgeRouting": "ORTHOGONAL"
        },

        children: persons.map(p => ({
            id: p.id.toString(),
            width: 150,
            height: 140
        })),

        edges: []
    };

    persons.forEach(p => {

        if (p.fatherId) {
            graph.edges.push({
                id: `father_${p.id}`,
                sources: [p.fatherId.toString()],
                targets: [p.id.toString()]
            });
        }

        if (p.motherId) {
            graph.edges.push({
                id: `mother_${p.id}`,
                sources: [p.motherId.toString()],
                targets: [p.id.toString()]
            });
        }

    });

    const layout = await elk.layout(graph);

    const nodeMap = {};
    const edgeMap = {};

    const nodePositions = {};

    layout.children.forEach(node => {

        nodeMap[node.id] = node;

        nodePositions[node.id] = {
            x: node.x,
            y: node.y,
            width: 150,
            height: 140
        };

        const person =
            persons.find(x => x.id.toString() == node.id);

        const card = document.createElement("div");

        card.style.position = "absolute";

        card.style.left = node.x + "px";

        card.style.top = node.y + "px";

        card.style.width = "150px";

        card.style.height = "140px";

        card.style.background = "white";

        card.style.borderRadius = "18px";

        card.style.boxShadow = "0 4px 10px rgba(0,0,0,.15)";

        card.style.border =
            person.gender == "Erkek"
                ? "3px solid #4A90E2"
                : "3px solid #ff5ca8";

        card.style.display = "flex";

        card.style.flexDirection = "column";

        card.style.alignItems = "center";

        card.style.justifyContent = "center";

        const img = document.createElement("img");

        img.src = person.photo || "/images/default-user.png";

        img.style.width = "70px";

        img.style.height = "70px";

        img.style.borderRadius = "50%";

        img.style.objectFit = "cover";

        img.style.marginBottom = "10px";

        const name = document.createElement("div");

        name.innerHTML =
            person.firstName +
            "<br>" +
            person.lastName;

        name.style.fontWeight = "bold";

        name.style.textAlign = "center";

        card.appendChild(img);

        card.appendChild(name);

        cardsLayer.appendChild(card);

    });

    layout.edges.forEach(edge => {


        const drawnCouples = new Set();

        persons.forEach(person => {

            if (!person.spouseId)
                return;

            const key = [person.id, person.spouseId].sort().join("-");

            if (drawnCouples.has(key))
                return;

            drawnCouples.add(key);

            const p1 = nodePositions[person.id];
            const p2 = nodePositions[person.spouseId];

            if (!p1 || !p2)
                return;

            // Çizgi
            const line = document.createElementNS(
                "http://www.w3.org/2000/svg",
                "line"
            );

            const x1 = p1.x + p1.width;
            const y1 = p1.y + p1.height / 2;

            const x2 = p2.x;
            const y2 = p2.y + p2.height / 2;

            line.setAttribute("x1", x1);
            line.setAttribute("y1", y1);

            line.setAttribute("x2", x2);
            line.setAttribute("y2", y2);

            line.setAttribute("stroke", "#444");
            line.setAttribute("stroke-width", "3");

            svg.appendChild(line);

            // ❤️ Kalp
            const heart = document.createElementNS(
                "http://www.w3.org/2000/svg",
                "text"
            );

            heart.setAttribute("x", (x1 + x2) / 2);
            heart.setAttribute("y", (y1 + y2) / 2 + 6);

            heart.setAttribute("text-anchor", "middle");
            heart.setAttribute("font-size", "18");
            heart.setAttribute("font-weight", "bold");
            heart.setAttribute("fill", "#ff3b6b");

            heart.textContent = "❤";

            svg.appendChild(heart);

        });

        if (!edge.sections) return;


        edge.sections.forEach(section => {

            const polyline = document.createElementNS(
                "http://www.w3.org/2000/svg",
                "polyline"
            );

            let points = `${section.startPoint.x},${section.startPoint.y} `;

            if (section.bendPoints) {
                section.bendPoints.forEach(point => {
                    points += `${point.x},${point.y} `;
                });
            }

            points += `${section.endPoint.x},${section.endPoint.y}`;

            polyline.setAttribute("points", points);
            polyline.setAttribute("fill", "none");
            polyline.setAttribute("stroke", "#555");
            polyline.setAttribute("stroke-width", "2");

            svg.appendChild(polyline);

        });


        edgeMap[edge.id] = edge;
    });
     // PDF İndir

     document.getElementById("btnPdf")
         .addEventListener("click", async () => {

             const element =
                 document.getElementById("familyTreeContainer");

             const canvas = await html2canvas(element, {

                 scale: 2,
                 useCORS: true,
                 backgroundColor: "#ffffff"

             });

             const imgData = canvas.toDataURL("image/png");

             const { jsPDF } = window.jspdf;

             const pdf = new jsPDF(
                 "landscape",
                 "mm",
                 "a4"
             );

             const pdfWidth = pdf.internal.pageSize.getWidth();
             const pdfHeight = pdf.internal.pageSize.getHeight();

             pdf.addImage(
                 imgData,
                 "PNG",
                 0,
                 0,
                 pdfWidth,
                 pdfHeight
             );

             pdf.save("TamSoyAgaci.pdf");

         });

});