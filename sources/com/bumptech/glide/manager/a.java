package com.bumptech.glide.manager;

import android.content.Context;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements ConnectivityMonitor {
    public final Context a;
    public final ConnectivityMonitor.ConnectivityListener b;

    public a(Context context, ConnectivityMonitor.ConnectivityListener connectivityListener) {
        this.a = context.getApplicationContext();
        this.b = connectivityListener;
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public final void onStart() {
        i iVarA = i.a(this.a);
        ConnectivityMonitor.ConnectivityListener connectivityListener = this.b;
        synchronized (iVarA) {
            iVarA.b.add(connectivityListener);
            if (!iVarA.c && !iVarA.b.isEmpty()) {
                iVarA.c = iVarA.a.register();
            }
        }
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public final void onStop() {
        i iVarA = i.a(this.a);
        ConnectivityMonitor.ConnectivityListener connectivityListener = this.b;
        synchronized (iVarA) {
            iVarA.b.remove(connectivityListener);
            if (iVarA.c && iVarA.b.isEmpty()) {
                iVarA.a.unregister();
                iVarA.c = false;
            }
        }
    }

    @Override // com.bumptech.glide.manager.LifecycleListener
    public final void onDestroy() {
    }
}
