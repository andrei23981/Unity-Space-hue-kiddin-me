# Model use-case example

* **Google Colab Notebook:** (https://colab.research.google.com/drive/1OCe7HOuNFiGChZumwYkdNr0HYHUS9HDZ?usp=sharing)

## Cum funcționează evaluarea și feedback-ul

În **Hue Kiddin' Me?**, evaluarea folosește două componente care se completează: un model vizual care notează desenul și un agent RL care decide ce sfat primește jucătorul.

| Componentă | Model / Tehnologie | Ce face concret | Input $\rightarrow$ Output |
| :--- | :--- | :--- | :--- |
| **1. Evaluare & Notare** | **Cloudflare `clef-flash`** (9B) | Compară desenul cu imaginea de referință, dă nota pe criterii (proporții, perspectivă, umbre) și blochează conținutul inadecvat. | **In:** Referință + desen + cerință<br>**Out:** Nota finală, scoruri pe criterii și greșeala principală |
| **2. Feedback Personalizat** | **Agent RL** | Alege cel mai util sfat sau ajutor (hint vizual, sfat scurt, lecție de *Theory* sau încurajare) din lista de recomandări pregătită de echipă. | **In:** Scorurile pe criterii, greșeala și nr. de încercări<br>**Out:** Sfatul optim ca jucătorul să își îmbunătățească desenul |

## Pașii la finalul unui nivel

1. **Notarea:** `clef-flash` analizează desenul și trimite nota împreună cu greșeala principală.
2. **Alegerea sfatului:** Dacă jucătorul nu a trecut nivelul, agentul RL analizează scorurile și încercările anterioare, apoi alege cea mai potrivită recomandare din strategia echipei.
3. **Adaptarea în timp:** La următoarea încercare, agentul primește ca recompensă diferența de punctaj (`scor_nou - scor_vechi`) și învață ce tip de ajutor funcționează cel mai bine pentru fiecare tip de jucător.

## Structura `EvaluationModel`

```text
Assets/Scripts/Evaluation/
├── ClefEvaluator.cs
└── EvaluationFlowController.cs
```

| Fișier | Ce implementează |
| :--- | :--- |
| **`ClefEvaluator.cs`** | Include structurile de date JSON, convertește desenul de pe canvas în Base64, apelează API-ul `clef-flash` de la Cloudflare prin `UnityWebRequest` și returnează scorul (0–100). |
| **`EvaluationFlowController.cs`** | Leagă evaluarea de UI-ul jocului: verifică dacă scorul atinge pragul de trecere și direcționează jucătorul spre *Salvare lucrare* sau reluarea desenului. |

## Evaluarea în versiunea actuală a jocului

Modelul `clef-flash` primește imaginea de referință, desenul jucătorului și cerința lecției, dacă este disponibilă. Notează doar desenul jucătorului. Bifele, X-urile și liniile ajutătoare din referință sunt indicii. Micile imperfecțiuni sunt acceptate.

| Criteriu | Pondere | Ce verifică |
| --- | ---: | --- |
| Completitudine | 30% | Cât din ce s-a cerut apare în desen. |
| Formă și structură | 50% | Cât de bine se recunosc formele și relațiile dintre părți. |
| Traseu | 20% | Cât de line și continue sunt liniile sau contururile. |

Modelul dă un scor de la **0 la 4** pentru fiecare criteriu. Unity îl combină cu celelalte scoruri într-o notă de la **1 la 10**. De exemplu, scorurile **4, 3 și 3** dau **8,43**, afișat în joc ca **8.4 / 10**.

O pânză goală este detectată înainte de trimitere. Desenele respinse sau evaluările neconcludente nu primesc notă. Jocul afișează nota fără sfaturi; fluxul cu agent RL descris mai sus nu este folosit în versiunea actuală.
