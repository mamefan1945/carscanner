package com.bumptech.glide.manager;

import android.content.Context;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.os.AsyncTask;
import android.util.Log;
import com.bumptech.glide.util.GlideSuppliers;
import defpackage.t8;
import defpackage.vv1;
import defpackage.xv1;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h implements vv1 {
    public static final Executor g = AsyncTask.SERIAL_EXECUTOR;
    public final Context a;
    public final d b;
    public final GlideSuppliers.GlideSupplier c;
    public volatile boolean d;
    public volatile boolean e;
    public final t8 f = new t8(this, (byte) 2);

    public h(Context context, GlideSuppliers.GlideSupplier glideSupplier, d dVar) {
        this.a = context.getApplicationContext();
        this.c = glideSupplier;
        this.b = dVar;
    }

    public final boolean a() {
        try {
            NetworkInfo activeNetworkInfo = ((ConnectivityManager) this.c.get()).getActiveNetworkInfo();
            return activeNetworkInfo != null && activeNetworkInfo.isConnected();
        } catch (RuntimeException e) {
            if (Log.isLoggable("ConnectivityMonitor", 5)) {
                Log.w("ConnectivityMonitor", "Failed to determine connectivity status when connectivity changed", e);
            }
            return true;
        }
    }

    @Override // defpackage.vv1
    public final boolean register() {
        g.execute(new xv1(this, (byte) 0));
        return true;
    }

    @Override // defpackage.vv1
    public final void unregister() {
        g.execute(new xv1(this, (byte) 1));
    }
}
