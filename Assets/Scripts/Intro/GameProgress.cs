// 임시 진행 데이터 (씬이 바뀌어도 유지됨)
public static class GameProgress
{
    public static int CurrentDay = 1;
    public static int Gold = 0;

    public static void ResetProgress()
    {
        CurrentDay = 1;
        Gold = 0;
    }
}
