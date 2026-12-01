package defpackage;

import com.bumptech.glide.RequestManager;
import com.bumptech.glide.manager.ConnectivityMonitor;
import com.bumptech.glide.manager.RequestTracker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xk1 implements ConnectivityMonitor.ConnectivityListener {
    public final RequestTracker a;
    public final /* synthetic */ RequestManager b;

    public xk1(RequestManager requestManager, RequestTracker requestTracker) {
        this.b = requestManager;
        this.a = requestTracker;
    }

    @Override // com.bumptech.glide.manager.ConnectivityMonitor.ConnectivityListener
    public final void a(boolean z) {
        if (z) {
            synchronized (this.b) {
                this.a.restartRequests();
            }
        }
    }
}
