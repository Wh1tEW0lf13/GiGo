import pandas as pd
import matplotlib.pyplot as plt

df = pd.read_csv("generation_times.csv", sep=None, engine="python")
df.columns = [c.strip() for c in df.columns]

max_df = (
    df.groupby("NumberOfRooms", as_index=False)[
        ["ResourcesLoad_ms", "RoomsGen_ms", "ValuablesGen_ms", "Total_ms"]
    ]
    .max()
    .sort_values("NumberOfRooms")
)

print(max_df.to_string(index=False))

fig, ax = plt.subplots(figsize=(10, 5.5), dpi=300)
fig.patch.set_facecolor("white")

series = [
    ("ResourcesLoad_ms", "Wczytywanie Resources", "#6B7280", "s", "--"),
    ("RoomsGen_ms", "Generacja pokoi (RoomPlacer)", "#1D4ED8", "o", "-"),
    ("ValuablesGen_ms", "Rozmieszczanie przedmiotów (SpawnValuables)", "#059669", "^", "-"),
    ("Total_ms", "Całkowity czas generacji", "#B91C1C", "D", "-"),
]

for col, label, color, marker, linestyle in series:
    ax.plot(
        max_df["NumberOfRooms"],
        max_df[col],
        label=label,
        color=color,
        marker=marker,
        linestyle=linestyle,
        linewidth=2,
        markersize=6,
    )

for _, row in max_df.iterrows():
    ax.annotate(
        f"{row['Total_ms']:.2f} ms",
        (row["NumberOfRooms"], row["Total_ms"]),
        textcoords="offset points",
        xytext=(0, 8),
        ha="center",
        fontsize=8.5,
        color="#B91C1C",
    )

ax.set_title("Maksymalne czasy poszczególnych etapów generacji poziomu", fontsize=12, fontweight="bold")
ax.set_xlabel("Liczba pokoi (NumberOfRooms)", fontsize=10)
ax.set_ylabel("Maksymalny czas wykonania [ms]", fontsize=10)
ax.set_ylim(0, max_df["Total_ms"].max() * 1.18)
ax.grid(True, linestyle="--", alpha=0.4)
ax.legend(loc="upper left", fontsize=9, frameon=True)

plt.tight_layout()
plt.savefig("wykres_max_czasy_generacji.png", dpi=300)
plt.savefig("wykres_max_czasy_generacji.pdf")