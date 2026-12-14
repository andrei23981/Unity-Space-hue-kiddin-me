# Exemplu de utilizare

## Butonul Evaluate: apeleaza `Evaluate()`

**Functia care porneste evaluarea este `Evaluate()` din `EvaluationFlowController`:**

```csharp
controller.Evaluate(referinta, desenJucator);
```

Acest apel se pune in functia legata la butonul **Evaluate**.
Primul argument este imaginea de referinta, al doilea este desenul jucatorului.

## Campurile din script

In scriptul tau declari campurile si le legi din Inspector:

```csharp
public EvaluationFlowController controller;
public UnityEngine.UI.Text notaText;
/* Imagini RGB24/RGBA32, cu Read/Write activ. */
public Texture2D referinta;
public Texture2D desenJucator;
```

## Afisarea rezultatului in UI

In `Start()`, conectezi o singura data rezultatul la textul din UI:

```csharp
controller.EvaluationCompleted += rezultat => notaText.text =
    rezultat.IsRejected ? "Desen respins" : $"{rezultat.Score:F2}/10";
controller.EvaluationFailed += eroare => notaText.text = eroare;
```
