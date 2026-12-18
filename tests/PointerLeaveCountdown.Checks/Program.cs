using OverTranslate.Services;

var countdown = new PointerLeaveCountdown();
void Check(bool expected, bool eligible, bool inside, long time, string scenario)
{
    if (countdown.ShouldClose(eligible, inside, time, 500) != expected)
        throw new Exception("Failed: " + scenario);
    Console.WriteLine("PASS: " + scenario);
}

Check(false, true, false, 1000, "leave starts timer");
Check(false, true, false, 1499, "499 ms is too early");
Check(true, true, false, 1500, "500 ms closes");
countdown.Reset();
Check(false, true, false, 2000, "new leave");
Check(false, true, true, 2400, "re-entry cancels");
Check(false, true, false, 2500, "leave again restarts");
Check(false, true, false, 2999, "second leave below threshold");
Check(true, true, false, 3000, "second leave at threshold");
countdown.Reset();
Check(false, true, false, 4000, "leave before busy");
Check(false, false, false, 4499, "busy or popup cancels");
Check(false, false, false, 9000, "cannot close while blocked");
Check(false, true, false, 9001, "unblocked starts fresh");
Check(true, true, false, 9501, "unblocked full delay");
countdown.Reset();
Check(false, true, true, 10000, "selection or toolbar prevents countdown");
Check(false, true, true, 20000, "hover never closes");
