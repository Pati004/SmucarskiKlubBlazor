window.createGrafDrzav = function (data) {
    bb.generate({
        bindto: "#countryChart",
        data: {
            columns: [
                ["Stevilo smucarjev"].concat(data.map(x => x.count))
            ],
            type: "bar",
            colors: {
                "Stevilo smucarjev": "#36a2eb"
            }
        },
        axis: {
            x: {
                type: "category",
                categories: data.map(x => x.country),
                tick: {
                    rotate: 15,
                    multiline: false
                }
            },
            y: {
                label: "Stevilo smucarjev"
            }
        },
        bar: {
            width: {
                ratio: 0.5
            }
        }
    });
};

window.createGrafStarost = function (data) {
    bb.generate({
        bindto: "#oldestSkiersChart",
        data: {
            columns: [
                ["Starost"].concat(data.map(x => x.age))
            ],
            type: "bar",
            colors: {
                "Starost": "#ff6384"
            }
        },
        axis: {
            x: {
                type: "category",
                categories: data.map(x => x.name),
                tick: {
                    rotate: 15,
                    multiline: false
                }
            },
            y: {
                label: "Starost",
                min: 0
            }
        },
        bar: {
            width: {
                ratio: 0.5
            }
        }
    });
};

window.createGrafKlubi = function (data) {
    bb.generate({
        bindto: "#clubsChart",
        data: {
            columns: [
                ["Stevilo smucarjev"].concat(data.map(x => x.count))
            ],
            type: "bar",
            colors: {
                "Stevilo smucarjev": "#4bc0c0"
            }
        },
        axis: {
            x: {
                type: "category",
                categories: data.map(x => x.name),
                tick: {
                    rotate: 15,
                    multiline: false
                }
            },
            y: {
                label: "Stevilo smucarjev",
                min: 0
            }
        },
        bar: {
            width: {
                ratio: 0.5
            }
        }
    });
};

window.createGrafMesta = function (data) {
    bb.generate({
        bindto: "#citiesChart",
        data: {
            columns: [
                ["Stevilo klubov"].concat(data.map(x => x.count))
            ],
            type: "bar",
            colors: {
                "Stevilo klubov": "#ffce56"
            }
        },
        axis: {
            x: {
                type: "category",
                categories: data.map(x => x.city),
                tick: {
                    rotate: 15,
                    multiline: false
                }
            },
            y: {
                label: "Stevilo klubov",
                min: 0
            }
        },
        bar: {
            width: {
                ratio: 0.5
            }
        }
    });
};