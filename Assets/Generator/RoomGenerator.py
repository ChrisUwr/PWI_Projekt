import json
import random
import os

FOLDER = os.path.dirname(os.path.abspath(__file__))
Max_Glebokosc = 5


Start = {"width": 35.0, "height": 35.0, "doors": [
    {"position": {"x": 0.0, "y": 17.5}, "direction": {"x": 0.0, "y": 1.0}},
    {"position": {"x": 0.0, "y": -17.5}, "direction": {"x": 0.0, "y": -1.0}},
    {"position": {"x": -17.5, "y": 0.0}, "direction": {"x": -1.0, "y": 0.0}},
    {"position": {"x": 17.5, "y": 0.0}, "direction": {"x": 1.0, "y": 0.0}},
]}


def drzwi_miejsce(pokoj, x, y):
    wynik = []
    for d in pokoj["doors"]:
        drzwi_x = x + d["position"]["x"]
        drzwi_y = y + d["position"]["y"]
        wynik.append((drzwi_x, drzwi_y, d["direction"]["x"], d["direction"]["y"]))
    return wynik


def ciag(pokoje, drzwi, ile):
    wynik = []
    ax, ay, kx, ky = drzwi

    for _ in range(ile):
        pasujace = []
        for i, p in enumerate(pokoje):
            for n, d in enumerate(p["doors"]):
                if d["direction"]["x"] == -kx and d["direction"]["y"] == -ky:
                    pasujace.append((i, n))

        if not pasujace:
            print("Brak pasujacych drzwi dla kierunku", kx, ky)
            break

        i, n = random.choice(pasujace)
        poz = pokoje[i]["doors"][n]["position"]
        x, y = ax - poz["x"], ay - poz["y"]
        wynik.append({"index": i, "x": x, "y": y})

        wyjscia = drzwi_miejsce(pokoje[i], x, y)
        del wyjscia[n]
        if not wyjscia:
            break
        ax, ay, kx, ky = random.choice(wyjscia)

    return wynik


def generowanie(pokoje):
    wynik = [{"index": -1, "x": 0.0, "y": 0.0}]
    for drzwi in drzwi_miejsce(Start, 0, 0):
        ile = random.randint(1, Max_Glebokosc)
        wynik += ciag(pokoje, drzwi, ile)
    return wynik


if __name__ == "__main__":
    with open(os.path.join(FOLDER, "RoomDataTest.json")) as f:
        pokoje = json.load(f)["rooms"]

    wynik = generowanie(pokoje)
    with open(os.path.join(FOLDER, "layout.json"), "w") as f:
        json.dump({"rooms": wynik}, f, indent=2)
    print("Liczba pokoi w layout.json:", len(wynik))
