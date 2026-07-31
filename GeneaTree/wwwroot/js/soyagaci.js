FamilyTree.templates.tommy.size = [180, 70];

FamilyTree.templates.tommy.node =
    '<rect x="0" y="0" rx="12" ry="12" width="180" height="70" fill="#ffffff" stroke="#dbe3f0" stroke-width="1"></rect>';

FamilyTree.templates.tommy.img_0 =
    '<clipPath id="{randId}">' +
    '<circle cx="35" cy="35" r="22"></circle>' +
    '</clipPath>' +
    '<image preserveAspectRatio="xMidYMid slice" clip-path="url(#{randId})" x="13" y="13" width="44" height="44" xlink:href="{val}"></image>';

FamilyTree.templates.tommy.field_0 =
    '<text x="70" y="33" style="font-size:15px;font-weight:600;fill:#2d3748;">{val}</text>';

document.addEventListener("DOMContentLoaded", function () {

    if (typeof FamilyTree === "undefined") {
        alert("FamilyTree.js yüklenemedi!");
        return;
    }

    const nodes = persons.map(p => ({
        id: p.id,
        pids: p.spouseId ? [p.spouseId] : [],
        fid: p.fatherId,
        mid: p.motherId,
        name: p.firstName + " " + p.lastName,
        img: p.photo || ""
    }));

    new FamilyTree(document.getElementById("familyTree"), {

        mouseScrool: FamilyTree.action.zoom,

        nodeBinding: {
            field_0: "name",
            img_0: "img"
        },

        template: "tommy",

        scaleInitial: FamilyTree.match.boundary,

        nodeMouseClick: FamilyTree.action.none,

        nodes: nodes

    });

});