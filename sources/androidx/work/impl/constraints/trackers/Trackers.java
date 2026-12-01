package androidx.work.impl.constraints.trackers;

import android.content.Context;
import androidx.work.impl.constraints.NetworkState;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import defpackage.qw;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Trackers {
    public final Context a;
    public final ConstraintTracker b;
    public final BatteryNotLowTracker c;
    public final ConstraintTracker d;
    public final ConstraintTracker e;

    public /* synthetic */ Trackers(Context context, TaskExecutor taskExecutor, ConstraintTracker constraintTracker, BatteryNotLowTracker batteryNotLowTracker, ConstraintTracker constraintTracker2, ConstraintTracker constraintTracker3, int i, qw qwVar) {
        if ((i & 4) != 0) {
            Context applicationContext = context.getApplicationContext();
            applicationContext.getClass();
            constraintTracker = new BatteryChargingTracker(applicationContext, taskExecutor);
        }
        ConstraintTracker constraintTracker4 = constraintTracker;
        if ((i & 8) != 0) {
            Context applicationContext2 = context.getApplicationContext();
            applicationContext2.getClass();
            batteryNotLowTracker = new BatteryNotLowTracker(applicationContext2, taskExecutor);
        }
        BatteryNotLowTracker batteryNotLowTracker2 = batteryNotLowTracker;
        if ((i & 16) != 0) {
            Context applicationContext3 = context.getApplicationContext();
            applicationContext3.getClass();
            constraintTracker2 = NetworkStateTrackerKt.NetworkStateTracker(applicationContext3, taskExecutor);
        }
        ConstraintTracker constraintTracker5 = constraintTracker2;
        if ((i & 32) != 0) {
            Context applicationContext4 = context.getApplicationContext();
            applicationContext4.getClass();
            constraintTracker3 = new StorageNotLowTracker(applicationContext4, taskExecutor);
        }
        this(context, taskExecutor, constraintTracker4, batteryNotLowTracker2, constraintTracker5, constraintTracker3);
    }

    public final ConstraintTracker<Boolean> getBatteryChargingTracker() {
        return this.b;
    }

    public final BatteryNotLowTracker getBatteryNotLowTracker() {
        return this.c;
    }

    public final Context getContext() {
        return this.a;
    }

    public final ConstraintTracker<NetworkState> getNetworkStateTracker() {
        return this.d;
    }

    public final ConstraintTracker<Boolean> getStorageNotLowTracker() {
        return this.e;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Trackers(Context context, TaskExecutor taskExecutor, ConstraintTracker<Boolean> constraintTracker) {
        this(context, taskExecutor, constraintTracker, null, null, null, 56, null);
        context.getClass();
        taskExecutor.getClass();
        constraintTracker.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Trackers(Context context, TaskExecutor taskExecutor, ConstraintTracker<Boolean> constraintTracker, BatteryNotLowTracker batteryNotLowTracker) {
        this(context, taskExecutor, constraintTracker, batteryNotLowTracker, null, null, 48, null);
        context.getClass();
        taskExecutor.getClass();
        constraintTracker.getClass();
        batteryNotLowTracker.getClass();
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Trackers(Context context, TaskExecutor taskExecutor, ConstraintTracker<Boolean> constraintTracker, BatteryNotLowTracker batteryNotLowTracker, ConstraintTracker<NetworkState> constraintTracker2) {
        this(context, taskExecutor, constraintTracker, batteryNotLowTracker, constraintTracker2, null, 32, null);
        context.getClass();
        taskExecutor.getClass();
        constraintTracker.getClass();
        batteryNotLowTracker.getClass();
        constraintTracker2.getClass();
    }

    public Trackers(Context context, TaskExecutor taskExecutor, ConstraintTracker<Boolean> constraintTracker, BatteryNotLowTracker batteryNotLowTracker, ConstraintTracker<NetworkState> constraintTracker2, ConstraintTracker<Boolean> constraintTracker3) {
        context.getClass();
        taskExecutor.getClass();
        constraintTracker.getClass();
        batteryNotLowTracker.getClass();
        constraintTracker2.getClass();
        constraintTracker3.getClass();
        this.a = context;
        this.b = constraintTracker;
        this.c = batteryNotLowTracker;
        this.d = constraintTracker2;
        this.e = constraintTracker3;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Trackers(Context context, TaskExecutor taskExecutor) {
        this(context, taskExecutor, null, null, null, null, 60, null);
        context.getClass();
        taskExecutor.getClass();
    }
}
