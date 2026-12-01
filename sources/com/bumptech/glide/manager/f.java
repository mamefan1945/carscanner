package com.bumptech.glide.manager;

import android.net.ConnectivityManager;
import android.util.Log;
import com.bumptech.glide.util.GlideSuppliers;
import defpackage.vv1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f implements vv1 {
    public boolean a;
    public final d b;
    public final GlideSuppliers.GlideSupplier c;
    public final e d = new e(this);

    public f(GlideSuppliers.GlideSupplier glideSupplier, d dVar) {
        this.c = glideSupplier;
        this.b = dVar;
    }

    @Override // defpackage.vv1
    public final boolean register() {
        GlideSuppliers.GlideSupplier glideSupplier = this.c;
        this.a = ((ConnectivityManager) glideSupplier.get()).getActiveNetwork() != null;
        try {
            ((ConnectivityManager) glideSupplier.get()).registerDefaultNetworkCallback(this.d);
            return true;
        } catch (RuntimeException e) {
            if (Log.isLoggable("ConnectivityMonitor", 5)) {
                Log.w("ConnectivityMonitor", "Failed to register callback", e);
            }
            return false;
        }
    }

    @Override // defpackage.vv1
    public final void unregister() {
        ((ConnectivityManager) this.c.get()).unregisterNetworkCallback(this.d);
    }
}
