[System.Serializable]
public class SummaryDTO {
    public GradeEnum highestGrade = GradeEnum.None;
    public string calenderText = string.Empty;
    public bool IsAssaigned => this.highestGrade >= GradeEnum.C;

    public SummaryDTO(GradeEnum highestGrade, string calenderText) {
        this.highestGrade = highestGrade;
        this.calenderText = calenderText;
    }
}