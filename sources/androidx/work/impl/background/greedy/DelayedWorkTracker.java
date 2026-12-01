package androidx.work.impl.background.greedy;

import androidx.work.Clock;
import androidx.work.Logger;
import androidx.work.RunnableScheduler;
import androidx.work.impl.model.WorkSpec;
import defpackage.w23;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DelayedWorkTracker {
    public static final String e = Logger.tagWithPrefix("DelayedWorkTracker");
    public final GreedyScheduler a;
    public final RunnableScheduler b;
    public final Clock c;
    public final HashMap d = new HashMap();

    public DelayedWorkTracker(GreedyScheduler greedyScheduler, RunnableScheduler runnableScheduler, Clock clock) {
        this.a = greedyScheduler;
        this.b = runnableScheduler;
        this.c = clock;
    }

    public void schedule(WorkSpec workSpec, long j) {
        String str = workSpec.id;
        HashMap map = this.d;
        Runnable runnable = (Runnable) map.remove(str);
        RunnableScheduler runnableScheduler = this.b;
        if (runnable != null) {
            runnableScheduler.b(runnable);
        }
        w23 w23Var = new w23(this, workSpec, (byte) 7, false);
        map.put(workSpec.id, w23Var);
        runnableScheduler.a(w23Var, j - this.c.currentTimeMillis());
    }

    public void unschedule(String str) {
        Runnable runnable = (Runnable) this.d.remove(str);
        if (runnable != null) {
            this.b.b(runnable);
        }
    }
}
