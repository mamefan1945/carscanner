package defpackage;

import android.content.IntentFilter;
import android.util.Log;
import com.bumptech.glide.manager.g;
import com.bumptech.glide.manager.h;
import com.bumptech.glide.util.Util;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xv1 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ h b;

    public /* synthetic */ xv1(h hVar, byte b) {
        this.a = b;
        this.b = hVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        switch (this.a) {
            case 0:
                h hVar = this.b;
                hVar.d = hVar.a();
                try {
                    h hVar2 = this.b;
                    hVar2.a.registerReceiver(hVar2.f, new IntentFilter("android.net.conn.CONNECTIVITY_CHANGE"));
                    this.b.e = true;
                } catch (SecurityException e) {
                    if (Log.isLoggable("ConnectivityMonitor", 5)) {
                        Log.w("ConnectivityMonitor", "Failed to register", e);
                    }
                    this.b.e = false;
                    return;
                }
                break;
            case 1:
                if (this.b.e) {
                    this.b.e = false;
                    h hVar3 = this.b;
                    hVar3.a.unregisterReceiver(hVar3.f);
                    break;
                }
                break;
            default:
                boolean z = this.b.d;
                h hVar4 = this.b;
                hVar4.d = hVar4.a();
                if (z != this.b.d) {
                    if (Log.isLoggable("ConnectivityMonitor", 3)) {
                        Log.d("ConnectivityMonitor", "connectivity changed, isConnected: " + this.b.d);
                    }
                    h hVar5 = this.b;
                    Util.postOnUiThread(new g(hVar5, hVar5.d));
                }
                break;
        }
    }
}
