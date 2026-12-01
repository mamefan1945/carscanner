package defpackage;

import android.net.ConnectivityManager;
import android.net.Network;
import android.net.NetworkCapabilities;
import android.os.Build;
import androidx.work.Logger;
import androidx.work.impl.constraints.trackers.NetworkStateTrackerKt;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p61 extends ConnectivityManager.NetworkCallback {
    public final /* synthetic */ q61 a;

    public p61(q61 q61Var) {
        this.a = q61Var;
    }

    @Override // android.net.ConnectivityManager.NetworkCallback
    public final void onCapabilitiesChanged(Network network, NetworkCapabilities networkCapabilities) {
        network.getClass();
        networkCapabilities.getClass();
        Logger.get().debug(NetworkStateTrackerKt.a, "Network capabilities changed: " + networkCapabilities);
        int i = Build.VERSION.SDK_INT;
        q61 q61Var = this.a;
        q61Var.setState(i >= 28 ? NetworkStateTrackerKt.getActiveNetworkState(networkCapabilities) : NetworkStateTrackerKt.getActiveNetworkState(q61Var.f));
    }

    @Override // android.net.ConnectivityManager.NetworkCallback
    public final void onLost(Network network) {
        network.getClass();
        Logger.get().debug(NetworkStateTrackerKt.a, "Network connection lost");
        q61 q61Var = this.a;
        q61Var.setState(NetworkStateTrackerKt.getActiveNetworkState(q61Var.f));
    }
}
