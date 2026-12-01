package androidx.work.impl.background.greedy;

import android.content.Context;
import android.os.Build;
import android.text.TextUtils;
import androidx.work.Configuration;
import androidx.work.Constraints;
import androidx.work.Logger;
import androidx.work.RunnableScheduler;
import androidx.work.WorkInfo;
import androidx.work.WorkRequest;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.constraints.OnConstraintsStateChangedListener;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.constraints.WorkConstraintsTrackerKt;
import androidx.work.impl.constraints.trackers.Trackers;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import androidx.work.impl.utils.ProcessUtils;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import defpackage.b70;
import defpackage.ch0;
import defpackage.fn0;
import defpackage.g9;
import defpackage.sx1;
import defpackage.tx1;
import defpackage.vn;
import defpackage.vx1;
import defpackage.wg2;
import defpackage.wu0;
import defpackage.xd1;
import defpackage.xq1;
import java.util.HashMap;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GreedyScheduler implements xq1, OnConstraintsStateChangedListener, b70 {
    public static final String o = Logger.tagWithPrefix("GreedyScheduler");
    public final Context a;
    public DelayedWorkTracker c;
    public boolean d;
    public final vx1 f;
    public final xd1 g;
    public final wg2 h;
    public final Configuration i;
    public final HashMap j;
    public Boolean k;
    public final WorkConstraintsTracker l;
    public final TaskExecutor m;
    public final vn n;
    public final HashMap b = new HashMap();
    public final Object e = new Object();

    public GreedyScheduler(Context context, Configuration configuration, Trackers trackers, xd1 xd1Var, wg2 wg2Var, TaskExecutor taskExecutor) {
        int i = tx1.a;
        vx1.Companion.getClass();
        this.f = new g9(new wu0((byte) 1));
        this.j = new HashMap();
        this.a = context;
        RunnableScheduler runnableScheduler = configuration.getRunnableScheduler();
        this.c = new DelayedWorkTracker(this, runnableScheduler, configuration.getClock());
        this.n = new vn(runnableScheduler, wg2Var);
        this.m = taskExecutor;
        this.l = new WorkConstraintsTracker(trackers);
        this.i = configuration;
        this.g = xd1Var;
        this.h = wg2Var;
    }

    public final void a(WorkGenerationalId workGenerationalId) {
        fn0 fn0Var;
        synchronized (this.e) {
            fn0Var = (fn0) this.b.remove(workGenerationalId);
        }
        if (fn0Var != null) {
            Logger.get().debug(o, "Stopping tracking for " + workGenerationalId);
            fn0Var.c(null);
        }
    }

    public final long b(WorkSpec workSpec) {
        long jMax;
        synchronized (this.e) {
            try {
                WorkGenerationalId workGenerationalIdGenerationalId = WorkSpecKt.generationalId(workSpec);
                ch0 ch0Var = (ch0) this.j.get(workGenerationalIdGenerationalId);
                if (ch0Var == null) {
                    ch0Var = new ch0(workSpec.runAttemptCount, this.i.getClock().currentTimeMillis());
                    this.j.put(workGenerationalIdGenerationalId, ch0Var);
                }
                jMax = (((long) Math.max((workSpec.runAttemptCount - ch0Var.a) - 5, 0)) * WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS) + ch0Var.b;
            } catch (Throwable th) {
                throw th;
            }
        }
        return jMax;
    }

    @Override // defpackage.xq1
    public void cancel(String str) {
        Boolean boolValueOf = this.k;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(ProcessUtils.isDefaultProcess(this.a, this.i));
            this.k = boolValueOf;
        }
        boolean zBooleanValue = boolValueOf.booleanValue();
        String str2 = o;
        if (!zBooleanValue) {
            Logger.get().info(str2, "Ignoring schedule request in non-main process");
            return;
        }
        if (!this.d) {
            this.g.b(this);
            this.d = true;
        }
        Logger.get().debug(str2, "Cancelling work ID " + str);
        DelayedWorkTracker delayedWorkTracker = this.c;
        if (delayedWorkTracker != null) {
            delayedWorkTracker.unschedule(str);
        }
        for (sx1 sx1Var : this.f.remove(str)) {
            this.n.c(sx1Var);
            wg2 wg2Var = this.h;
            wg2Var.getClass();
            wg2Var.b(sx1Var, WorkInfo.STOP_REASON_UNKNOWN);
        }
    }

    @Override // defpackage.xq1
    public boolean hasLimitedSchedulingSlots() {
        return false;
    }

    @Override // androidx.work.impl.constraints.OnConstraintsStateChangedListener
    public void onConstraintsStateChanged(WorkSpec workSpec, ConstraintsState constraintsState) {
        WorkGenerationalId workGenerationalIdGenerationalId = WorkSpecKt.generationalId(workSpec);
        boolean z = constraintsState instanceof ConstraintsState.ConstraintsMet;
        wg2 wg2Var = this.h;
        vn vnVar = this.n;
        String str = o;
        vx1 vx1Var = this.f;
        if (z) {
            if (vx1Var.i(workGenerationalIdGenerationalId)) {
                return;
            }
            Logger.get().debug(str, "Constraints met: Scheduling work ID " + workGenerationalIdGenerationalId);
            sx1 sx1VarE = vx1Var.e(workGenerationalIdGenerationalId);
            vnVar.d(sx1VarE);
            wg2Var.getClass();
            wg2Var.a(sx1VarE, null);
            return;
        }
        Logger.get().debug(str, "Constraints not met: Cancelling work ID " + workGenerationalIdGenerationalId);
        sx1 sx1VarK = vx1Var.k(workGenerationalIdGenerationalId);
        if (sx1VarK != null) {
            vnVar.c(sx1VarK);
            int reason = ((ConstraintsState.ConstraintsNotMet) constraintsState).getReason();
            wg2Var.getClass();
            wg2Var.b(sx1VarK, reason);
        }
    }

    @Override // defpackage.b70
    public void onExecuted(WorkGenerationalId workGenerationalId, boolean z) {
        sx1 sx1VarK = this.f.k(workGenerationalId);
        if (sx1VarK != null) {
            this.n.c(sx1VarK);
        }
        a(workGenerationalId);
        if (z) {
            return;
        }
        synchronized (this.e) {
            this.j.remove(workGenerationalId);
        }
    }

    @Override // defpackage.xq1
    public void schedule(WorkSpec... workSpecArr) {
        Boolean boolValueOf = this.k;
        if (boolValueOf == null) {
            boolValueOf = Boolean.valueOf(ProcessUtils.isDefaultProcess(this.a, this.i));
            this.k = boolValueOf;
        }
        if (!boolValueOf.booleanValue()) {
            Logger.get().info(o, "Ignoring schedule request in a secondary process");
            return;
        }
        if (!this.d) {
            this.g.b(this);
            this.d = true;
        }
        HashSet<WorkSpec> hashSet = new HashSet();
        HashSet hashSet2 = new HashSet();
        for (WorkSpec workSpec : workSpecArr) {
            if (!this.f.i(WorkSpecKt.generationalId(workSpec))) {
                long jMax = Math.max(workSpec.calculateNextRunTime(), b(workSpec));
                long jCurrentTimeMillis = this.i.getClock().currentTimeMillis();
                if (workSpec.state == WorkInfo.State.ENQUEUED) {
                    if (jCurrentTimeMillis < jMax) {
                        DelayedWorkTracker delayedWorkTracker = this.c;
                        if (delayedWorkTracker != null) {
                            delayedWorkTracker.schedule(workSpec, jMax);
                        }
                    } else if (workSpec.hasConstraints()) {
                        Constraints constraints = workSpec.constraints;
                        if (constraints.requiresDeviceIdle()) {
                            Logger.get().debug(o, "Ignoring " + workSpec + ". Requires device idle.");
                        } else if (Build.VERSION.SDK_INT < 24 || !constraints.hasContentUriTriggers()) {
                            hashSet.add(workSpec);
                            hashSet2.add(workSpec.id);
                        } else {
                            Logger.get().debug(o, "Ignoring " + workSpec + ". Requires ContentUri triggers.");
                        }
                    } else if (!this.f.i(WorkSpecKt.generationalId(workSpec))) {
                        Logger.get().debug(o, "Starting work for " + workSpec.id);
                        sx1 sx1VarC = this.f.c(workSpec);
                        this.n.d(sx1VarC);
                        wg2 wg2Var = this.h;
                        wg2Var.getClass();
                        wg2Var.a(sx1VarC, null);
                    }
                }
            }
        }
        synchronized (this.e) {
            try {
                if (!hashSet.isEmpty()) {
                    Logger.get().debug(o, "Starting tracking for " + TextUtils.join(",", hashSet2));
                    for (WorkSpec workSpec2 : hashSet) {
                        WorkGenerationalId workGenerationalIdGenerationalId = WorkSpecKt.generationalId(workSpec2);
                        if (!this.b.containsKey(workGenerationalIdGenerationalId)) {
                            this.b.put(workGenerationalIdGenerationalId, WorkConstraintsTrackerKt.listen(this.l, workSpec2, this.m.getTaskCoroutineDispatcher(), this));
                        }
                    }
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public void setDelayedWorkTracker(DelayedWorkTracker delayedWorkTracker) {
        this.c = delayedWorkTracker;
    }
}
