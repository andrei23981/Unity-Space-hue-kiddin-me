# Hue Kiddin' Me?


## Cerințe
* versiunea exactă **Unity `6000.3.30f1` (6.3 LTS)** 

## Cum descarci și deschizi proiectul

1. **Clonează repository-ul:**
   ```bash
   git clone https://github.com/andrei23981/Unity-Space-hue-kiddin-me.git
   ```

2. **Deschide-l în Unity Hub:**
   * Apasă **Add** → **Add project from disk**.
   * Selectează folderul `Unity-Space-hue-kiddin-me` descărcat mai devreme
   * La prima deschidere, Unity va genera automat folderul `Library`

## Flux de lucru pe Git

Înainte să începi să lucrezi (ca să iei modificările colegilor):
```bash
git pull
```

După ce ai salvat în Unity (**Ctrl + S**) și vrei să urci modificările tale:
```bash
git add .
git commit -m "Descriere scurta a modificarilor"
git push
```

> **Sfat:** Evitați să modificați doi colegi aceeași scenă (`.unity`) în același timp pentru a preveni conflictele la merge.