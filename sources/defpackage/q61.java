package defpackage;

import android.content.Context;
import android.net.ConnectivityManager;
import androidx.work.Logger;
import androidx.work.impl.constraints.trackers.ConstraintTracker;
import androidx.work.impl.constraints.trackers.NetworkStateTrackerKt;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q61 extends ConstraintTracker {
    public final ConnectivityManager f;
    public final p61 g;

    public q61(Context context, TaskExecutor taskExecutor) {
        super(context, taskExecutor);
        Object systemService = getAppContext().getSystemService("connectivity");
        systemService.getClass();
        this.f = (ConnectivityManager) systemService;
        this.g = new p61(this);
    }

    @Override // androidx.work.impl.constraints.trackers.ConstraintTracker
    public final Object readSystemState() {
        return NetworkStateTrackerKt.getActiveNetworkState(this.f);
    }

    @Override // androidx.work.impl.constraints.trackers.ConstraintTracker
    public final void startTracking() {
        try {
            Logger.get().debug(NetworkStateTrackerKt.a, "Registering network callback");
            ConnectivityManager connectivityManager = this.f;
            p61 p61Var = this.g;
            connectivityManager.getClass();
            p61Var.getClass();
            connectivityManager.registerDefaultNetworkCallback(p61Var);
        } catch (IllegalArgumentException e) {
            Logger.get().error(NetworkStateTrackerKt.a, "Received exception while registering network callback", e);
        } catch (SecurityException e2) {
            Logger.get().error(NetworkStateTrackerKt.a, "Received exception while registering network callback", e2);
        }
    }

    @Override // androidx.work.impl.constraints.trackers.ConstraintTracker
    public final void stopTracking() {
        try {
            Logger.get().debug(NetworkStateTrackerKt.a, "Unregistering network callback");
            this.f.unregisterNetworkCallback(this.g);
        } catch (IllegalArgumentException e) {
            Logger.get().error(NetworkStateTrackerKt.a, "Received exception while unregistering network callback", e);
        } catch (SecurityException e2) {
            Logger.get().error(NetworkStateTrackerKt.a, "Received exception while unregistering network callback", e2);
        }
    }
}
