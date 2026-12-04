namespace Exhibition.ContractsLib.Content;

// Ét trin på siden Affaldshierarki. Bruges både når indholdet hentes (GET) og gemmes (PUT), da det er det samme.
// Pose er Ottos stilling: "Standing", "Waving" eller "Walking"
public record WasteStepContent(string Title, string Icon, string Color, string Description,
                               string Example, string OttoTip, string Pose, bool Mirrored);
