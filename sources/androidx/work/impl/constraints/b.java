package androidx.work.impl.constraints;

import android.net.ConnectivityManager;
import android.net.Network;
import android.net.NetworkCapabilities;
import androidx.work.Logger;
import defpackage.kc;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends ConnectivityManager.NetworkCallback {
    public static final a Companion = new a();
    public final kc a;

    public b(kc kcVar) {
        this.a = kcVar;
    }

    @Override // android.net.ConnectivityManager.NetworkCallback
    public final void onCapabilitiesChanged(Network network, NetworkCapabilities networkCapabilities) {
        network.getClass();
        networkCapabilities.getClass();
        Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController onCapabilitiesChanged callback");
        this.a.invoke(ConstraintsState.ConstraintsMet.INSTANCE);
    }

    @Override // android.net.ConnectivityManager.NetworkCallback
    public final void onLost(Network network) {
        network.getClass();
        Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController onLost callback");
        this.a.invoke(new ConstraintsState.ConstraintsNotMet(7));
    }
}
